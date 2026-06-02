using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TEST_TRPO.Models;
using TEST_TRPO.Utilities;

namespace TEST_TRPO
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var culture = new CultureInfo("ru-RU");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            builder.Services.AddControllersWithViews(options =>
            {
                options.ModelBinderProviders.Insert(0, new DecimalModelBinderProvider());
            });

            builder.Services.AddDbContext<MyDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                });

            var app = builder.Build();

            // Инициализация БД: миграции + создание ролей и пользователей
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<MyDbContext>();
                dbContext.Database.Migrate();
                SeedData(dbContext);
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "login",
                pattern: "{*url}",
                defaults: new { controller = "Account", action = "Login" });

            app.Run();
        }

        // Создание ролей и тестовых пользователей
        private static void SeedData(MyDbContext context)
        {
            // Роли
            var roleNames = new[] { "Администратор", "Страховой агент", "Юрист", "Бухгалтер", "Руководитель" };
            foreach (var roleName in roleNames)
            {
                if (!context.Roles.Any(r => r.RoleName == roleName))
                {
                    context.Roles.Add(new Role { RoleName = roleName });
                    context.SaveChanges();
                    Console.WriteLine($"✅ Создана роль: {roleName}");
                }
            }

            // Пользователи (все с паролем "123456")
            var users = new[]
            {
                new { Login = "admin", FullName = "Администратор Системы", Position = "Администратор", Email = "admin@insurance.ru", RoleName = "Администратор" },
                new { Login = "agent", FullName = "Иванов Иван Иванович", Position = "Страховой агент", Email = "agent@insurance.ru", RoleName = "Страховой агент" },
                new { Login = "lawyer", FullName = "Петров Пётр Петрович", Position = "Юрист", Email = "lawyer@insurance.ru", RoleName = "Юрист" },
                new { Login = "accountant", FullName = "Сидорова Анна Михайловна", Position = "Бухгалтер", Email = "accountant@insurance.ru", RoleName = "Бухгалтер" },
                new { Login = "manager", FullName = "Козлов Дмитрий Сергеевич", Position = "Руководитель", Email = "manager@insurance.ru", RoleName = "Руководитель" }
            };

            foreach (var u in users)
            {
                if (!context.Users.Any(x => x.Login == u.Login))
                {
                    var role = context.Roles.First(r => r.RoleName == u.RoleName);
                    var passwordHash = PasswordHasher.HashPassword("123456");

                    context.Users.Add(new User
                    {
                        Login = u.Login,
                        PasswordHash = passwordHash,
                        FullName = u.FullName,
                        Position = u.Position,
                        Email = u.Email,
                        RoleId = role.RoleId
                    });
                    context.SaveChanges();
                    Console.WriteLine($"✅ Создан пользователь: {u.Login} / 123456 ({u.RoleName})");
                }
            }
        }
    }
}
