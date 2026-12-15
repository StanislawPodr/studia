using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Controllers;

public class ArticleController(ShopContext context, IWebHostEnvironment environment) : Controller
{
    private const long MaxImageSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

    // GET: Article
    public async Task<IActionResult> Index()
    {
        var articles = await context.Articles
            .Include(a => a.Category)
            .OrderBy(a => a.Name)
            .ToListAsync();

        return View(articles);
    }

    // GET: Article/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var article = await context.Articles
            .Include(a => a.Category)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (article is null)
        {
            return NotFound();
        }

        return View(article);
    }

    // GET: Article/Create
    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesAsync();
        return View(new Article());
    }

    // POST: Article/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Name,Price,ExpireDate,CategoryId")] Article article,
        IFormFile? imageFile)
    {
        if (await context.Articles.AnyAsync(a => a.Name == article.Name))
        {
            ModelState.AddModelError(nameof(article.Name), "Towar o tej nazwie już istnieje.");
        }

        if (!await context.Categories.AnyAsync(c => c.Id == article.CategoryId))
        {
            ModelState.AddModelError(nameof(article.CategoryId), "Wybrana kategoria nie istnieje.");
        }

        ValidateImage(imageFile);

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(article.CategoryId);
            return View(article);
        }

        if (imageFile is { Length: > 0 })
        {
            article.FilePath = await SaveImageAsync(imageFile);
        }

        context.Articles.Add(article);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Article/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var article = await context.Articles.FindAsync(id);
        if (article is null)
        {
            return NotFound();
        }

        await PopulateCategoriesAsync(article.CategoryId);
        return View(article);
    }

    // POST: Article/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Name,Price,ExpireDate,CategoryId")] Article article)
    {
        var existingArticle = await context.Articles.FindAsync(id);
        if (existingArticle is null)
        {
            return NotFound();
        }

        if (await context.Articles.AnyAsync(a => a.Name == article.Name && a.Id != id))
        {
            ModelState.AddModelError(nameof(article.Name), "Towar o tej nazwie już istnieje.");
        }

        if (!await context.Categories.AnyAsync(c => c.Id == article.CategoryId))
        {
            ModelState.AddModelError(nameof(article.CategoryId), "Wybrana kategoria nie istnieje.");
        }

        if (!ModelState.IsValid)
        {
            article.Id = id;
            article.FilePath = existingArticle.FilePath;
            await PopulateCategoriesAsync(article.CategoryId);
            return View(article);
        }

        // Zdjęcie można dodać tylko przy tworzeniu towaru, dlatego zachowujemy dotychczasową ścieżkę.
        existingArticle.Name = article.Name;
        existingArticle.Price = article.Price;
        existingArticle.ExpireDate = article.ExpireDate;
        existingArticle.CategoryId = article.CategoryId;

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Article/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var article = await context.Articles
            .Include(a => a.Category)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (article is null)
        {
            return NotFound();
        }

        return View(article);
    }

    // POST: Article/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var article = await context.Articles.FindAsync(id);
        if (article is not null)
        {
            DeleteImageFile(article.FilePath);
            context.Articles.Remove(article);
            await context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesAsync(object? selectedCategory = null)
    {
        var categories = await context.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewData["Categories"] = new SelectList(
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

    private void DeleteImageFile(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        var fileName = Path.GetFileName(filePath);
        if (string.IsNullOrWhiteSpace(fileName) || fileName == "default.jpg")
        {
            return;
        }

        var fullPath = Path.Combine(environment.WebRootPath, "pictures", fileName);
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }
}
