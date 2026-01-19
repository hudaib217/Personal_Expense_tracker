using DailyExpensetracker.Data;
using DailyExpensetracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DailyExpensetracker.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExpenseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Check if user is logged in
        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId") != null;
        }

        private int GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 0;
        }

        // GET: Expense
        public async Task<IActionResult> Index(int? categoryId, DateTime? startDate, DateTime? endDate)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = GetCurrentUserId();
            ViewBag.Username = HttpContext.Session.GetString("Username");

            // Get user's categories for filter dropdown
            ViewBag.Categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();

            // Build query
            var query = _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.UserId == userId);

            // Apply filters
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(e => e.CategoryId == categoryId.Value);
                ViewBag.SelectedCategoryId = categoryId.Value;
            }

            if (startDate.HasValue)
            {
                query = query.Where(e => e.Date >= startDate.Value);
                ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            }

            if (endDate.HasValue)
            {
                query = query.Where(e => e.Date <= endDate.Value);
                ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
            }

            var expenses = await query
                .OrderByDescending(e => e.Date)
                .ThenByDescending(e => e.CreatedAt)
                .ToListAsync();

            // Calculate total
            ViewBag.TotalExpenses = expenses.Sum(e => e.Amount);

            return View(expenses);
        }

        // GET: Expense/Create
        public async Task<IActionResult> Create()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = GetCurrentUserId();
            ViewBag.Username = HttpContext.Session.GetString("Username");

            // Get user's categories
            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "Name");

            return View();
        }

        // POST: Expense/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Expense expense)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = GetCurrentUserId();

            // Remove validation for navigation properties
            ModelState.Remove("Category");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                expense.UserId = userId;
                expense.CreatedAt = DateTime.Now;

                _context.Expenses.Add(expense);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Expense added successfully!";
                return RedirectToAction(nameof(Index));
            }

            // Reload categories if validation fails
            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            ViewBag.Username = HttpContext.Session.GetString("Username");

            return View(expense);
        }

        // GET: Expense/Edit/5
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

            var expense = await _context.Expenses
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

            if (expense == null)
            {
                return NotFound();
            }

            // Get user's categories
            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "Name", expense.CategoryId);

            return View(expense);
        }

        // POST: Expense/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Expense expense)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id != expense.Id)
            {
                return NotFound();
            }

            int userId = GetCurrentUserId();

            // Remove validation for navigation properties
            ModelState.Remove("Category");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                try
                {
                    // Ensure the expense belongs to the current user
                    var existingExpense = await _context.Expenses
                        .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

                    if (existingExpense == null)
                    {
                        return NotFound();
                    }

                    existingExpense.Title = expense.Title;
                    existingExpense.Description = expense.Description;
                    existingExpense.Amount = expense.Amount;
                    existingExpense.Date = expense.Date;
                    existingExpense.CategoryId = expense.CategoryId;

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Expense updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExpenseExists(expense.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Reload categories if validation fails
            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "Name", expense.CategoryId);
            ViewBag.Username = HttpContext.Session.GetString("Username");

            return View(expense);
        }

        // GET: Expense/Delete/5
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

            var expense = await _context.Expenses
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

            if (expense == null)
            {
                return NotFound();
            }

            return View(expense);
        }

        // POST: Expense/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = GetCurrentUserId();

            var expense = await _context.Expenses
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Expense deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ExpenseExists(int id)
        {
            return _context.Expenses.Any(e => e.Id == id);
        }
    }
}
