using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Controllers;

public class ShopController(ShopContext context) : Controller
{
    // GET: Shop?categoryId=1
    public async Task<IActionResult> Index(int? categoryId)
    {
        var categories = await context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewData["Categories"] = new SelectList(
            categories,
            nameof(Category.Id),
            nameof(Category.Name),
            categoryId);
        ViewData["CategoryId"] = categoryId;

        var articles = context.Articles
            .Include(a => a.Category)
            .AsQueryable();

        if (categoryId is not null)
        {
            articles = articles.Where(a => a.CategoryId == categoryId);
        }

        return View(await articles.OrderBy(a => a.Name).ToListAsync());
    }

    // GET: Shop/Details/5
    public async Task<IActionResult> Details(int? id, int? categoryId)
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

        ViewData["CategoryId"] = categoryId;
        return View(article);
    }
}
