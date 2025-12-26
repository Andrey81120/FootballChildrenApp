using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FootballChildrenApp.Data;
using FootballChildrenApp.Models;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace FootballChildrenApp.Controllers
{
    public class SchedulesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SchedulesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Schedules
        public async Task<IActionResult> Index(int? groupId)
        {
            var schedules = _context.Schedules
                .Include(s => s.Group)
                .AsQueryable();

            if (groupId.HasValue)
            {
                schedules = schedules.Where(s => s.GroupId == groupId);
                ViewBag.GroupName = await _context.Groups
                    .Where(g => g.Id == groupId)
                    .Select(g => g.Name)
                    .FirstOrDefaultAsync();
            }

            ViewBag.GroupId = groupId;
            return View(await schedules.OrderBy(s => s.DateTime).ToListAsync());
        }

        // GET: Schedules/Create
        public IActionResult Create(int? groupId)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                var schedule = new Schedule();

                // Загружаем все группы для выпадающего списка
                var groups = _context.Groups.ToList();
                ViewBag.Groups = groups;

                if (groupId.HasValue && groupId.Value > 0)
                {
                    // Устанавливаем GroupId в модели
                    schedule.GroupId = groupId.Value;

                    // Загружаем имя группы для отображения
                    var group = groups.FirstOrDefault(g => g.Id == groupId.Value);
                    if (group != null)
                    {
                        ViewBag.GroupName = group.Name;
                    }

                    ViewBag.GroupId = groupId.Value;
                }

                return View(schedule);
            }
            return RedirectToAction("Index", new { groupId = groupId });
        }

        // POST: Schedules/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Schedule schedule)
        {
            Console.WriteLine($"=== DEBUG Create Schedule ===");
            Console.WriteLine($"GroupId: {schedule.GroupId}");
            Console.WriteLine($"DateTime: {schedule.DateTime}");
            Console.WriteLine($"Duration: {schedule.Duration}");

            // Ручная валидация вместо ModelState.IsValid
            var errors = new List<string>();

            if (schedule.GroupId <= 0)
            {
                errors.Add("Группа обязательна");
                ModelState.AddModelError("GroupId", "Группа обязательна");
            }

            if (schedule.DateTime < DateTime.Now)
            {
                errors.Add("Дата и время занятия должны быть в будущем");
                ModelState.AddModelError("DateTime", "Дата и время занятия должны быть в будущем");
            }

            if (schedule.Duration < 30 || schedule.Duration > 180)
            {
                errors.Add("Продолжительность должна быть от 30 до 180 минут");
                ModelState.AddModelError("Duration", "Продолжительность должна быть от 30 до 180 минут");
            }

            if (errors.Count == 0)
            {
                try
                {
                    _context.Add(schedule);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Занятие успешно добавлено!";
                    Console.WriteLine($"=== Schedule ADDED to DB ===");
                    return RedirectToAction(nameof(Index), new { groupId = schedule.GroupId });
                }
                catch (Exception ex)
                {
                    errors.Add($"Ошибка при добавлении занятия: {ex.Message}");
                    ModelState.AddModelError("", $"Ошибка при добавлении занятия: {ex.Message}");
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
            if (schedule.GroupId > 0)
            {
                var group = await _context.Groups.FindAsync(schedule.GroupId);
                if (group != null)
                {
                    ViewBag.GroupName = group.Name;
                    ViewBag.GroupId = schedule.GroupId;
                }
            }

            return View(schedule);
        }

        // GET: Schedules/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                if (id == null)
                {
                    return NotFound();
                }

                var schedule = await _context.Schedules.FindAsync(id);
                if (schedule == null)
                {
                    return NotFound();
                }

                ViewBag.Groups = _context.Groups.ToList();
                return View(schedule);
            }
            return RedirectToAction("Index");
        }

        // POST: Schedules/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Schedule schedule)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                if (id != schedule.Id)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(schedule);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Занятие успешно обновлено!";
                        return RedirectToAction(nameof(Index), new { groupId = schedule.GroupId });
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!ScheduleExists(schedule.Id))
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
                return View(schedule);
            }
            return RedirectToAction("Index", new { groupId = schedule.GroupId });
        }

        // GET: Schedules/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                if (id == null)
                {
                    return NotFound();
                }

                var schedule = await _context.Schedules
                    .Include(s => s.Group)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (schedule == null)
                {
                    return NotFound();
                }

                return View(schedule);
            }
            return RedirectToAction("Index");
        }

        // POST: Schedules/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                var schedule = await _context.Schedules.FindAsync(id);
                if (schedule != null)
                {
                    var groupId = schedule.GroupId;
                    _context.Schedules.Remove(schedule);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Занятие успешно удалено!";
                    return RedirectToAction(nameof(Index), new { groupId = groupId });
                }
            }
            return RedirectToAction("Index");
        }

        // ... существующие методы ...

        // GET: Schedules/Attendance/5 - Отметка посещаемости
        public async Task<IActionResult> Attendance(int? id)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                if (id == null)
                {
                    return NotFound();
                }

                var schedule = await _context.Schedules
                    .Include(s => s.Group)
                        .ThenInclude(g => g.Children)
                    .Include(s => s.Attendances)
                        .ThenInclude(a => a.Child)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (schedule == null)
                {
                    return NotFound();
                }

                // Создаем записи посещаемости для детей, у которых их еще нет
                foreach (var child in schedule.Group.Children)
                {
                    if (!schedule.Attendances.Any(a => a.ChildId == child.Id))
                    {
                        schedule.Attendances.Add(new Attendance
                        {
                            ChildId = child.Id,
                            ScheduleId = schedule.Id,
                            IsPresent = false,
                            Note = ""
                        });
                    }
                }

                await _context.SaveChangesAsync();
                return View(schedule);
            }
            return RedirectToAction("Index", new { groupId = (await _context.Schedules.FindAsync(id))?.GroupId });
        }

        // POST: Schedules/UpdateAttendance
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAttendance(int scheduleId)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Coach"))
            {
                try
                {
                    var schedule = await _context.Schedules
                        .Include(s => s.Group)
                            .ThenInclude(g => g.Children)
                        .Include(s => s.Attendances)
                        .FirstOrDefaultAsync(s => s.Id == scheduleId);

                    if (schedule == null)
                    {
                        return Json(new { success = false, message = "Занятие не найдено" });
                    }

                    // Получаем всех детей группы
                    foreach (var child in schedule.Group.Children)
                    {
                        var isPresent = Request.Form[$"isPresent_{child.Id}"].ToString() == "true";
                        var note = Request.Form[$"note_{child.Id}"].ToString();

                        var attendance = schedule.Attendances?.FirstOrDefault(a => a.ChildId == child.Id);

                        if (attendance == null)
                        {
                            // Создаем новую запись посещаемости
                            attendance = new Attendance
                            {
                                ChildId = child.Id,
                                ScheduleId = scheduleId,
                                IsPresent = isPresent,
                                Note = note
                            };
                            _context.Attendances.Add(attendance);
                        }
                        else
                        {
                            // Обновляем существующую запись
                            attendance.IsPresent = isPresent;
                            attendance.Note = note;
                            _context.Attendances.Update(attendance);
                        }
                    }

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Посещаемость успешно сохранена!";
                    return RedirectToAction("ViewAttendance", new { id = scheduleId });
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Ошибка: {ex.Message}";
                    return RedirectToAction("Attendance", new { id = scheduleId });
                }
            }
            return RedirectToAction("Index");
        }

        // GET: Schedules/ViewAttendance/5 - Просмотр посещаемости
        public async Task<IActionResult> ViewAttendance(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var schedule = await _context.Schedules
                .Include(s => s.Group)
                .Include(s => s.Attendances)
                    .ThenInclude(a => a.Child)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (schedule == null)
            {
                return NotFound();
            }

            return View(schedule);
        }

        // ... остальной код контроллера ...




        private bool ScheduleExists(int id)
        {
            return _context.Schedules.Any(e => e.Id == id);
        }
    }
}