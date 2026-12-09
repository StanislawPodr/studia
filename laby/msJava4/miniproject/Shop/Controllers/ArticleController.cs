using Microsoft.AspNetCore.Mvc;
using Shop.Data;
using Shop.Models.ViewModels;

namespace Shop.Controllers;

public class ArticleController(IArticleContext articleContext) : Controller
{
    private readonly IArticleContext _articleContext = articleContext;

    // GET: Article
    public IActionResult Index()
    {
        return View(_articleContext.GetArticles());
    }

    // GET: Article/Details/{id}
    public IActionResult Details(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return NotFound();
        }

        var article = _articleContext.GetArticle(id);
        if (article is null)
        {
            return NotFound();
        }

        return View(article);
    }

    // GET: Article/Create
    public IActionResult Create()
    {
        return View(new ArticleModel());
    }

    // POST: Article/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ArticleModel article)
    {
        if (!string.IsNullOrWhiteSpace(article.Name) &&
            _articleContext.GetArticle(article.Name) is not null)
        {
            ModelState.AddModelError(nameof(article.Name), "Towar o tej nazwie już istnieje.");
        }

        if (!ModelState.IsValid)
        {
            return View(article);
        }

        _articleContext.AddArticle(article);
        return RedirectToAction(nameof(Index));
    }

    // GET: Article/Edit/{id}
    public IActionResult Edit(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return NotFound();
        }

        var article = _articleContext.GetArticle(id);
        if (article is null)
        {
            return NotFound();
        }

        return View(article);
    }

    // POST: Article/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(string id, ArticleModel article)
    {
        if (_articleContext.GetArticle(id) is null)
        {
            return NotFound();
        }

        // Nazwa jest kluczem towaru, więc nie można jej zmienić podczas edycji.
        article.Name = id;
        ModelState.Remove(nameof(article.Name));

        if (!ModelState.IsValid)
        {
            return View(article);
        }

        _articleContext.UpdateArticle(article);
        return RedirectToAction(nameof(Index));
    }

    // GET: Article/Delete/{id}
    public IActionResult Delete(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return NotFound();
        }

        var article = _articleContext.GetArticle(id);
        if (article is null)
        {
            return NotFound();
        }

        return View(article);
    }

    // POST: Article/Delete/{id}
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(string id)
    {
        _articleContext.RemoveArticle(id);
        return RedirectToAction(nameof(Index));
    }
}
