using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Pages.Articles;

public class EditModel(ShopContext context) : PageModel
{
    [BindProperty]
    public Article Article { get; set; } = default!;

    public SelectList Categories { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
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

        Article = article;
        await PopulateCategoriesAsync(Article.CategoryId);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var existingArticle = await context.Articles.FindAsync(id);
        if (existingArticle is null)
        {
            return NotFound();
        }

        if (await context.Articles.AnyAsync(a => a.Name == Article.Name && a.Id != id))
        {
            ModelState.AddModelError($"{nameof(Article)}.{nameof(Article.Name)}", "Towar o tej nazwie już istnieje.");
        }

        if (!await context.Categories.AnyAsync(c => c.Id == Article.CategoryId))
        {
            ModelState.AddModelError($"{nameof(Article)}.{nameof(Article.CategoryId)}", "Wybrana kategoria nie istnieje.");
        }

        if (!ModelState.IsValid)
        {
            Article.Id = id;
            Article.FilePath = existingArticle.FilePath;
            await PopulateCategoriesAsync(Article.CategoryId);
            return Page();
        }

        // Zdjęcie można dodać tylko przy tworzeniu towaru, dlatego zachowujemy dotychczasową ścieżkę.
        existingArticle.Name = Article.Name;
        existingArticle.Price = Article.Price;
        existingArticle.ExpireDate = Article.ExpireDate;
        existingArticle.CategoryId = Article.CategoryId;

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
}
