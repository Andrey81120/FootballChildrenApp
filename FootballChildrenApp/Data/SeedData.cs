using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FootballChildrenApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FootballChildrenApp.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                // Создаем роли
                var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                string[] roleNames = { "Admin", "Coach", "Parent" };

                foreach (var roleName in roleNames)
                {
                    var roleExist = await roleManager.RoleExistsAsync(roleName);
                    if (!roleExist)
                    {
                        await roleManager.CreateAsync(new IdentityRole(roleName));
                    }
                }

                // Создаем администратора
                var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
                string adminEmail = "admin@football.com";
                string adminPassword = "Admin123!";

                var adminUser = await userManager.FindByEmailAsync(adminEmail);
                if (adminUser == null)
                {
                    adminUser = new IdentityUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };

                    var createAdmin = await userManager.CreateAsync(adminUser, adminPassword);
                    if (createAdmin.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                    }
                }

                // Создаем тестового тренера
                string coachEmail = "coach@football.com";
                string coachPassword = "Coach123!";

                var coachUser = await userManager.FindByEmailAsync(coachEmail);
                if (coachUser == null)
                {
                    coachUser = new IdentityUser
                    {
                        UserName = coachEmail,
                        Email = coachEmail,
                        EmailConfirmed = true
                    };

                    var createCoach = await userManager.CreateAsync(coachUser, coachPassword);
                    if (createCoach.Succeeded)
                    {
                        await userManager.AddToRoleAsync(coachUser, "Coach");
                    }
                }

                // Создаем тестового родителя
                string parentEmail = "parent@football.com";
                string parentPassword = "Parent123!";

                var parentUser = await userManager.FindByEmailAsync(parentEmail);
                if (parentUser == null)
                {
                    parentUser = new IdentityUser
                    {
                        UserName = parentEmail,
                        Email = parentEmail,
                        EmailConfirmed = true
                    };

                    var createParent = await userManager.CreateAsync(parentUser, parentPassword);
                    if (createParent.Succeeded)
                    {
                        await userManager.AddToRoleAsync(parentUser, "Parent");
                    }
                }

                // Создаем тестовые группы, если их нет
                if (!context.Groups.Any())
                {
                    context.Groups.AddRange(
                        new Group
                        {
                            Name = "Младшая группа",
                            AgeCategory = "6-8 лет",
                            Description = "Начальная подготовка"
                        },
                        new Group
                        {
                            Name = "Средняя группа",
                            AgeCategory = "9-11 лет",
                            Description = "Базовые навыки"
                        },
                        new Group
                        {
                            Name = "Старшая группа",
                            AgeCategory = "12-14 лет",
                            Description = "Углубленная подготовка"
                        }
                    );
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}