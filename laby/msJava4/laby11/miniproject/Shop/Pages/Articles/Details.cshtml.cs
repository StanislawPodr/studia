using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Pages.Articles;

public class DetailsModel(ShopContext context) : PageModel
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
}
