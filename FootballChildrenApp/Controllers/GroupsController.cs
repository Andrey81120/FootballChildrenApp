using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FootballChildrenApp.Data;
using FootballChildrenApp.Models;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;

namespace FootballChildrenApp.Controllers
{
    public class GroupsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GroupsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Groups - доступно всем авторизованным
        [Authorize]
        public async Task<IActionResult> Index()
        {
            // Включаем загрузку детей и расписаний для каждой группы
            var groups = await _context.Groups
                .Include(g => g.Children)      // Загружаем детей
                .Include(g => g.Schedules)     // Загружаем расписания
                .ToListAsync();

            return View(groups);
        }

        // GET: Groups/Details/5 - доступно всем авторизованным
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var group = await _context.Groups
                .Include(g => g.Children)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (group == null)
            {
                return NotFound();
            }

            return View(group);
        }

        public IActionResult Create()
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                return View();
            }
            return RedirectToAction("Index");
        }

        // POST: Groups/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Group group)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Add(group);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Группа успешно создана!";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"Ошибка при создании группы: {ex.Message}");
                    }
                }
                return View(group);
            }
            return RedirectToAction("Index");
        }

        // GET: Groups/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                if (id == null)
                {
                    return NotFound();
                }

                var group = await _context.Groups.FindAsync(id);
                if (group == null)
                {
                    return NotFound();
                }
                return View(group);
            }
            return RedirectToAction("Index");
        }

        // POST: Groups/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Group group)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                if (id != group.Id)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(group);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Группа успешно обновлена!";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!GroupExists(group.Id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                }
                return View(group);
            }
            return RedirectToAction("Index");
        }

        // GET: Groups/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (User.IsInRole("Admin"))
            {
                if (id == null)
                {
                    return NotFound();
                }

                var group = await _context.Groups
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (group == null)
                {
                    return NotFound();
                }

                return View(group);
            }
            return RedirectToAction("Index");
        }

        // POST: Groups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (User.IsInRole("Admin"))
            {
                var group = await _context.Groups.FindAsync(id);
                if (group != null)
                {
                    _context.Groups.Remove(group);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Группа успешно удалена!";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private bool GroupExists(int id)
        {
            return _context.Groups.Any(e => e.Id == id);
        }
    }
}