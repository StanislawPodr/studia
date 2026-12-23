using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Pages.Categories;

public class IndexModel(ShopContext context) : PageModel
{
    public IList<Category> Categories { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Categories = await context.Categories
            .Include(c => c.Articles)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
