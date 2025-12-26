using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FootballChildrenApp.Data;
using FootballChildrenApp.Models;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using System.Linq;
using System;
using System.Collections.Generic;

namespace FootballChildrenApp.Controllers
{
    [Authorize]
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

            return View(await schedules.OrderBy(s => s.DateTime).ToListAsync());
        }

        // GET: Schedules/Create
        [Authorize(Roles = "Admin,Coach")]
        public IActionResult Create(int? groupId)
        {
            var schedule = new Schedule();
            if (groupId.HasValue)
            {
                schedule.GroupId = groupId.Value;
            }

            ViewData["Groups"] = _context.Groups.ToList();
            return View(schedule);
        }

        // POST: Schedules/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coach")]
        public async Task<IActionResult> Create(Schedule schedule)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(schedule);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Занятие успешно добавлено!";
                    return RedirectToAction(nameof(Index), new { groupId = schedule.GroupId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Ошибка при добавлении занятия: {ex.Message}");
                }
            }

            ViewData["Groups"] = _context.Groups.ToList();
            return View(schedule);
        }

        // GET: Schedules/Attendance/5
        [Authorize(Roles = "Admin,Coach")]
        public async Task<IActionResult> Attendance(int? id)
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

            return View(schedule);
        }

        // POST: Schedules/UpdateAttendance
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coach")]
        public async Task<IActionResult> UpdateAttendance(int scheduleId, List<int> childIds)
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

                foreach (var childId in childIds)
                {
                    var isPresent = Request.Form[$"isPresent_{childId}"].ToString() == "true";
                    var note = Request.Form[$"note_{childId}"].ToString();

                    var attendance = schedule.Attendances?.FirstOrDefault(a => a.ChildId == childId);

                    if (attendance == null)
                    {
                        // Создаем новую запись посещаемости
                        attendance = new Attendance
                        {
                            ChildId = childId,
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
                return Json(new { success = true, message = "Посещаемость сохранена" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Ошибка: {ex.Message}" });
            }
        }

        // GET: Schedules/ViewAttendance/5 - для просмотра посещаемости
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
    }
}
