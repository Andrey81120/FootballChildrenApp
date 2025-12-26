using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FootballChildrenApp.Data;
using FootballChildrenApp.Models;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using System.Linq;

namespace FootballChildrenApp.Controllers
{
    [Authorize]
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

            return View(await children.ToListAsync());
        }

        // GET: Children/Create
        [Authorize(Roles = "Admin,Coach")]
        public IActionResult Create(int? groupId)
        {
            var child = new Child();
            if (groupId.HasValue)
            {
                child.GroupId = groupId.Value;
            }

            ViewData["Groups"] = _context.Groups.ToList();
            return View(child);
        }

        // POST: Children/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coach")]
        public async Task<IActionResult> Create(Child child) // Убрали [Bind]
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(child);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Ребенок успешно добавлен!";
                    return RedirectToAction(nameof(Index), new { groupId = child.GroupId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Ошибка при добавлении ребенка: {ex.Message}");
                }
            }

            ViewData["Groups"] = _context.Groups.ToList();
            return View(child);
        }
    }
}