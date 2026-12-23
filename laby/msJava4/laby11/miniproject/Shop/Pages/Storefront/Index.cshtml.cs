using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Pages.Storefront;

public class IndexModel(ShopContext context) : PageModel
{
    public IList<Article> Articles { get; set; } = default!;

    public SelectList Categories { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    public async Task OnGetAsync()
    {
        var categories = await context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        Categories = new SelectList(
            categories,
            nameof(Category.Id),
            nameof(Category.Name),
            CategoryId);

        var articles = context.Articles
            .Include(a => a.Category)
            .AsQueryable();

        if (CategoryId is not null)
        {
            articles = articles.Where(a => a.CategoryId == CategoryId);
        }

        Articles = await articles.OrderBy(a => a.Name).ToListAsync();
    }
}
