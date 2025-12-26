using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FootballChildrenApp.Data;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Threading.Tasks;

namespace FootballChildrenApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var groups = await _context.Groups
                .Include(g => g.Children)      // Загружаем детей
                .Include(g => g.Schedules)     // Загружаем расписания
                .ToListAsync();

            return View(groups);
        }

        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> MyChildren()
        {
            // В реальном приложении здесь бы была логика поиска детей по email родителя
            // Пока показываем все детей
            var children = await _context.Children
                .Include(c => c.Group)
                .ToListAsync();

            return View(children);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}