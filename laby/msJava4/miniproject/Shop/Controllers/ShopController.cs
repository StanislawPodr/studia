using System.Net;
using System.Net.Quic;
using System.Security.AccessControl;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Controllers;

public partial class ShopController(ShopContext context) : Controller
{
    [GeneratedRegex(@"^article(?<id>\d+)$")]
    private static partial Regex ArticleIdFromCookie();

    public record ArticleInCart(Article Article, int NumOfArticles);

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

    public async Task<IActionResult> ViewCart()
    {
        var cartCookies = Request.Cookies
            .Select(c => (match: ArticleIdFromCookie().Match(c.Key), cookie: c))
            .Where(mc => mc.match.Success
                      && int.TryParse(mc.match.Groups["id"].Value, out _)
                      && int.TryParse(mc.cookie.Value, out _))
            .ToDictionary(
                mc => int.Parse(mc.match.Groups["id"].Value),
                mc => int.Parse(mc.cookie.Value)
            );

        var dbArticles = await context.Articles
            .Include(a => a.Category)
            .Where(a => cartCookies.Keys.Contains(a.Id))
            .ToListAsync();

        var articles = dbArticles
            .Select(a => new ArticleInCart(a, cartCookies[a.Id]))
            .ToList();

        return View(articles);
    }

    public async Task<IActionResult> AddToCart(int? id)
    {
        var article = await context.Articles
            .FirstOrDefaultAsync(a => a.Id == id);

        if (article is not null)
        {
            int articleInCart = int.Parse(Request.Cookies[$"article{article.Id}"] ?? "0");
            Response.Cookies.Append($"article{article.Id}", $"{articleInCart + 1}", new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = true
            });
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> AddOneToCart(int? id)
    {
        var article = await context.Articles
            .FirstOrDefaultAsync(a => a.Id == id);

        if (article is not null)
        {
            int articleInCart = int.Parse(Request.Cookies[$"article{article.Id}"] ?? "0");
            Response.Cookies.Append($"article{article.Id}", $"{articleInCart + 1}", new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = true
            });
        }

        return RedirectToAction("ViewCart", "Shop");
    }

    public async Task<IActionResult> RemoveOneFromCart(int? id)
    {
        var article = await context.Articles
            .FirstOrDefaultAsync(a => a.Id == id);

        if (article is not null)
        {
            int articleInCart = int.Parse(Request.Cookies[$"article{article.Id}"] ?? "0");
            if (articleInCart > 1)
            {
                Response.Cookies.Append($"article{article.Id}", $"{articleInCart - 1}", new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(7),
                    HttpOnly = true
                });
            }
            else
            {
                Response.Cookies.Delete($"article{article.Id}", new CookieOptions
                {
                    HttpOnly = true
                });
            }
        }

        return RedirectToAction("ViewCart", "Shop");
    }

    public async Task<IActionResult> RemoveFromCart(int? id)
    {
        var article = await context.Articles
            .FirstOrDefaultAsync(a => a.Id == id);

        if (article is not null)
        {
            Response.Cookies.Delete($"article{article.Id}", new CookieOptions
            {
                HttpOnly = true
            });
        }

        return RedirectToAction("ViewCart", "Shop");
    }
}
