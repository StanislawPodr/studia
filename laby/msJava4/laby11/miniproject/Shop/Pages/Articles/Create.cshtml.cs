using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Pages.Articles;

public class CreateModel(ShopContext context, IWebHostEnvironment environment) : PageModel
{
    private const long MaxImageSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

    [BindProperty]
    public Article Article { get; set; } = new();

    [BindProperty]
    public IFormFile? ImageFile { get; set; }

    public SelectList Categories { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await PopulateCategoriesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await context.Articles.AnyAsync(a => a.Name == Article.Name))
        {
            ModelState.AddModelError($"{nameof(Article)}.{nameof(Article.Name)}", "Towar o tej nazwie już istnieje.");
        }

        if (!await context.Categories.AnyAsync(c => c.Id == Article.CategoryId))
        {
            ModelState.AddModelError($"{nameof(Article)}.{nameof(Article.CategoryId)}", "Wybrana kategoria nie istnieje.");
        }

        ValidateImage(ImageFile);

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(Article.CategoryId);
            return Page();
        }

        Article.Id = 0;
        Article.Category = null;
        Article.FilePath = null;

        if (ImageFile is { Length: > 0 })
        {
            Article.FilePath = await SaveImageAsync(ImageFile);
        }

        context.Articles.Add(Article);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }

    private async Task PopulateCategoriesAsync(object? selectedCategory = null)
    {
        var categories = await context.Categories.OrderBy(c => c.Name).ToListAsync();
        Categories = new SelectList(
            categories,
            nameof(Category.Id),
            nameof(Category.Name),
            selectedCategory);
    }

    private void ValidateImage(IFormFile? imageFile)
    {
        if (imageFile is null || imageFile.Length == 0)
        {
            return;
        }

        var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(extension))
        {
            ModelState.AddModelError(string.Empty, "Dozwolone formaty zdjęć: jpg, jpeg, png, gif, webp.");
        }

        if (imageFile.Length > MaxImageSize)
        {
            ModelState.AddModelError(string.Empty, "Zdjęcie nie może być większe niż 5 MB.");
        }
    }

    private async Task<string> SaveImageAsync(IFormFile imageFile)
    {
        var picturesDirectory = Path.Combine(environment.WebRootPath, "pictures");
        Directory.CreateDirectory(picturesDirectory);

        var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(picturesDirectory, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await imageFile.CopyToAsync(stream);

        return $"/pictures/{fileName}";
    }
}
