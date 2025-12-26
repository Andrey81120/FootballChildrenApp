using System;
using System.Linq;
using System.Threading.Tasks;
using FootballChildrenApp.Data;
using FootballChildrenApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FootballChildrenApp.Controllers
{
    public class ChildrenController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChildrenController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Children
        public async Task<IActionResult> Index(int? groupId)
        {
            var children = _context.Children.Include(c => c.Group).AsQueryable();

            if (groupId.HasValue)
            {
                children = children.Where(c => c.GroupId == groupId);
                ViewBag.GroupName = await _context.Groups
                    .Where(g => g.Id == groupId)
                    .Select(g => g.Name)
                    .FirstOrDefaultAsync();
            }

            ViewBag.GroupId = groupId;
            return View(await children.ToListAsync());
        }

        // GET: Children/Create
        public IActionResult Create(int? groupId)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                var child = new Child();

                // Загружаем все группы для выпадающего списка
                var groups = _context.Groups.ToList();

                // Создаем SelectList для тега-хелпера
                ViewBag.Groups = new SelectList(groups, "Id", "Name");

                if (groupId.HasValue && groupId.Value > 0)
                {
                    // Устанавливаем GroupId в модели
                    child.GroupId = groupId.Value;

                    // Загружаем имя группы для отображения
                    var group = groups.FirstOrDefault(g => g.Id == groupId.Value);
                    if (group != null)
                    {
                        ViewBag.GroupName = group.Name;
                        ViewBag.GroupId = groupId.Value;
                    }
                }

                return View(child);
            }
            return RedirectToAction("Index", new { groupId = groupId });
        }

        // POST: Children/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Child child)
        {
            Console.WriteLine($"=== DEBUG Create Child ===");
            Console.WriteLine($"GroupId: {child.GroupId}");
            Console.WriteLine($"FirstName: {child.FirstName}");
            Console.WriteLine($"LastName: {child.LastName}");
            Console.WriteLine($"BirthDate: {child.BirthDate}");

            // Ручная валидация вместо ModelState.IsValid
            var errors = new List<string>();

            if (child.GroupId <= 0)
            {
                errors.Add("Группа обязательна");
                ModelState.AddModelError("GroupId", "Группа обязательна");
            }

            if (string.IsNullOrEmpty(child.FirstName))
            {
                errors.Add("Имя обязательно");
                ModelState.AddModelError("FirstName", "Имя обязательно");
            }

            if (string.IsNullOrEmpty(child.LastName))
            {
                errors.Add("Фамилия обязательна");
                ModelState.AddModelError("LastName", "Фамилия обязательна");
            }

            if (child.BirthDate == DateTime.MinValue || child.BirthDate > DateTime.Now)
            {
                errors.Add("Дата рождения обязательна и должна быть в прошлом");
                ModelState.AddModelError("BirthDate", "Дата рождения обязательна и должна быть в прошлом");
            }

            if (errors.Count == 0)
            {
                try
                {
                    _context.Add(child);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Ребенок успешно добавлен!";
                    Console.WriteLine($"=== Child ADDED to DB ===");
                    return RedirectToAction(nameof(Index), new { groupId = child.GroupId });
                }
                catch (Exception ex)
                {
                    errors.Add($"Ошибка при добавлении ребенка: {ex.Message}");
                    ModelState.AddModelError("", $"Ошибка при добавлении ребенка: {ex.Message}");
                    Console.WriteLine($"Exception: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"=== Validation ERRORS ===");
                foreach (var error in errors)
                {
                    Console.WriteLine($"Error: {error}");
                }
                TempData["ErrorMessage"] = string.Join(", ", errors);
            }

            // Загружаем данные для повторного отображения формы
            ViewBag.Groups = _context.Groups.ToList();

            // Если GroupId был установлен, загружаем имя группы
            if (child.GroupId > 0)
            {
                var group = await _context.Groups.FindAsync(child.GroupId);
                if (group != null)
                {
                    ViewBag.GroupName = group.Name;
                    ViewBag.GroupId = child.GroupId;
                }
            }
            else if (Request.Form.ContainsKey("GroupId"))
            {
                // Пытаемся получить GroupId из формы
                var formGroupId = Request.Form["GroupId"].ToString();
                if (int.TryParse(formGroupId, out int gid) && gid > 0)
                {
                    child.GroupId = gid;
                    var group = await _context.Groups.FindAsync(gid);
                    if (group != null)
                    {
                        ViewBag.GroupName = group.Name;
                        ViewBag.GroupId = gid;
                    }
                }
            }

            return View(child);
        }

        // GET: Children/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                if (id == null)
                {
                    return NotFound();
                }

                var child = await _context.Children.FindAsync(id);
                if (child == null)
                {
                    return NotFound();
                }

                ViewBag.Groups = _context.Groups.ToList();
                return View(child);
            }
            return RedirectToAction("Index");
        }

        // POST: Children/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Child child)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                if (id != child.Id)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(child);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Данные ребенка успешно обновлены!";
                        return RedirectToAction(nameof(Index), new { groupId = child.GroupId });
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!ChildExists(child.Id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                }

                ViewBag.Groups = _context.Groups.ToList();
                return View(child);
            }
            return RedirectToAction("Index", new { groupId = child.GroupId });
        }

        // GET: Children/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                if (id == null)
                {
                    return NotFound();
                }

                var child = await _context.Children
                    .Include(c => c.Group)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (child == null)
                {
                    return NotFound();
                }

                return View(child);
            }
            return RedirectToAction("Index");
        }

        // POST: Children/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                var child = await _context.Children.FindAsync(id);
                if (child != null)
                {
                    var groupId = child.GroupId;
                    _context.Children.Remove(child);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Ребенок успешно удален!";
                    return RedirectToAction(nameof(Index), new { groupId = groupId });
                }
            }
            return RedirectToAction("Index");
        }

        // GET: Children/CreateSimple (тестовая форма)
        public IActionResult CreateSimple(int? groupId)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                ViewBag.GroupId = groupId;

                if (groupId.HasValue)
                {
                    var group = _context.Groups.FirstOrDefault(g => g.Id == groupId.Value);
                    ViewBag.GroupName = group?.Name;
                }

                ViewBag.Groups = _context.Groups.ToList();
                return View();
            }
            return RedirectToAction("Index", new { groupId = groupId });
        }

        private bool ChildExists(int id)
        {
            return _context.Children.Any(e => e.Id == id);
        }
    }
}