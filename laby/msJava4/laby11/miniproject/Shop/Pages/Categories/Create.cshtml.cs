using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Pages.Categories;

public class CreateModel(ShopContext context) : PageModel
{
    [BindProperty]
    public Category Category { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await context.Categories.AnyAsync(c => c.Name == Category.Name))
        {
            ModelState.AddModelError($"{nameof(Category)}.{nameof(Category.Name)}", "Kategoria o tej nazwie już istnieje.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Category.Id = 0;
        Category.Articles = new List<Article>();
        context.Categories.Add(Category);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
