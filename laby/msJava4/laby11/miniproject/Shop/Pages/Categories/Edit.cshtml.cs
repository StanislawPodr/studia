using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Pages.Categories;

public class EditModel(ShopContext context) : PageModel
{
    [BindProperty]
    public Category Category { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var category = await context.Categories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        Category = category;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (id != Category.Id)
        {
            return NotFound();
        }

        var existingCategory = await context.Categories.FindAsync(id);
        if (existingCategory is null)
        {
            return NotFound();
        }

        if (await context.Categories.AnyAsync(c => c.Name == Category.Name && c.Id != id))
        {
            ModelState.AddModelError($"{nameof(Category)}.{nameof(Category.Name)}", "Kategoria o tej nazwie już istnieje.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        existingCategory.Name = Category.Name;
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
