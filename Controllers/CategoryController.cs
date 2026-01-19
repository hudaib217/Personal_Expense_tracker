using DailyExpensetracker.Data;
using DailyExpensetracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DailyExpensetracker.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId") != null;
        }

        private int GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 0;
        }

        // GET: Category
        public async Task<IActionResult> Index()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = GetCurrentUserId();
            ViewBag.Username = HttpContext.Session.GetString("Username");

            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .Include(c => c.Expenses)
                .ToListAsync();

            return View(categories);
        }

        // GET: Category/Create
        public IActionResult Create()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View();
        }

        // POST: Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = GetCurrentUserId();

            ModelState.Remove("User");
            ModelState.Remove("Expenses");

            if (ModelState.IsValid)
            {
                // Check if category name already exists for this user
                var existingCategory = await _context.Categories
                    .FirstOrDefaultAsync(c => c.UserId == userId && c.Name == category.Name);

                if (existingCategory != null)
                {
                    ModelState.AddModelError("Name", "A category with this name already exists.");
                    ViewBag.Username = HttpContext.Session.GetString("Username");
                    return View(category);
                }

                category.UserId = userId;
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Category created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View(category);
        }

        // GET: Category/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id == null)
            {
                return NotFound();
            }

            int userId = GetCurrentUserId();
            ViewBag.Username = HttpContext.Session.GetString("Username");

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Category/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id != category.Id)
            {
                return NotFound();
            }

            int userId = GetCurrentUserId();

            ModelState.Remove("User");
            ModelState.Remove("Expenses");

            if (ModelState.IsValid)
            {
                try
                {
                    var existingCategory = await _context.Categories
                        .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

                    if (existingCategory == null)
                    {
                        return NotFound();
                    }

                    // Check if new name already exists
                    var duplicateCategory = await _context.Categories
                        .FirstOrDefaultAsync(c => c.UserId == userId && c.Name == category.Name && c.Id != id);

                    if (duplicateCategory != null)
                    {
                        ModelState.AddModelError("Name", "A category with this name already exists.");
                        ViewBag.Username = HttpContext.Session.GetString("Username");
                        return View(category);
                    }

                    existingCategory.Name = category.Name;
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Category updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View(category);
        }

        // GET: Category/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id == null)
            {
                return NotFound();
            }

            int userId = GetCurrentUserId();
            ViewBag.Username = HttpContext.Session.GetString("Username");

            var category = await _context.Categories
                .Include(c => c.Expenses)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (category == null)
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
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = GetCurrentUserId();

            var category = await _context.Categories
                .Include(c => c.Expenses)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (category != null)
            {
                if (category.Expenses.Any())
                {
                    TempData["Error"] = "Cannot delete category with existing expenses. Please reassign or delete the expenses first.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Category deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}
