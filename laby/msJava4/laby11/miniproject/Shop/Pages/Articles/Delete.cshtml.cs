using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Pages.Articles;

public class DeleteModel(ShopContext context, IWebHostEnvironment environment) : PageModel
{
    public Article Article { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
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

        Article = article;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var article = await context.Articles.FindAsync(id);
        if (article is not null)
        {
            DeleteImageFile(article.FilePath);
            context.Articles.Remove(article);
            await context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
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
