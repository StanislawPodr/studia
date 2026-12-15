using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Controllers;

public class CategoryController(ShopContext context) : Controller
{
    // GET: Category
    public async Task<IActionResult> Index()
    {
        var categories = await context.Categories
            .Include(c => c.Articles)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    // GET: Category/Details/5
    public async Task<IActionResult> Details(int? id)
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

        return View(category);
    }

    // GET: Category/Create
    public IActionResult Create()
    {
        return View(new Category());
    }

    // POST: Category/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Category category)
    {
        if (await context.Categories.AnyAsync(c => c.Name == category.Name))
        {
            ModelState.AddModelError(nameof(category.Name), "Kategoria o tej nazwie już istnieje.");
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Category/Edit/5
    public async Task<IActionResult> Edit(int? id)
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

        return View(category);
    }

    // POST: Category/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Category category)
    {
        if (id != category.Id)
        {
            return NotFound();
        }

        var existingCategory = await context.Categories.FindAsync(id);
        if (existingCategory is null)
        {
            return NotFound();
        }

        if (await context.Categories.AnyAsync(c => c.Name == category.Name && c.Id != id))
        {
            ModelState.AddModelError(nameof(category.Name), "Kategoria o tej nazwie już istnieje.");
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        existingCategory.Name = category.Name;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Category/Delete/5
    public async Task<IActionResult> Delete(int? id)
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

        return View(category);
    }

    // POST: Category/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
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
            return View(category);
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
