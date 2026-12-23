using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Pages.Categories;

public class DeleteModel(ShopContext context) : PageModel
{
    public Category Category { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var category = await context.Categories
            .Include(c => c.Articles)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        Category = category;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var category = await context.Categories
            .Include(c => c.Articles)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        if (category.Articles.Count > 0)
        {
            ModelState.AddModelError(string.Empty, "Nie można usunąć kategorii, która ma przypisane towary.");
            Category = category;
            return Page();
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
