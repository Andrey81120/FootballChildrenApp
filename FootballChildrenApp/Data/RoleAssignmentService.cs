using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace FootballChildrenApp.Data
{
    public class RoleAssignmentService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleAssignmentService(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task AssignRoleToNewUser(IdentityUser user)
        {
            // Проверяем, существует ли роль Parent
            if (!await _roleManager.RoleExistsAsync("Parent"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Parent"));
            }

            // Добавляем пользователю роль Parent по умолчанию
            if (!await _userManager.IsInRoleAsync(user, "Parent"))
            {
                await _userManager.AddToRoleAsync(user, "Parent");
            }
        }
    }
}