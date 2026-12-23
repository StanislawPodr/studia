using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Pages.Articles;

public class IndexModel(ShopContext context) : PageModel
{
    public IList<Article> Articles { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Articles = await context.Articles
            .Include(a => a.Category)
            .OrderBy(a => a.Name)
            .ToListAsync();
    }
}
