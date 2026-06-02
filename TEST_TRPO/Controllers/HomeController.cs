using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TEST_TRPO.Models;
using Microsoft.AspNetCore.Authorization;



namespace TEST_TRPO.Controllers
{
    [Authorize] // Добавляем этот атрибут
    public class HomeController : Controller
    {


            private readonly ILogger<HomeController> _logger;

            public HomeController(ILogger<HomeController> logger)
            {
                _logger = logger;
            }

            public IActionResult Index()
            {
                ViewBag.UserName = User.Identity.Name; // Получаем логин пользователя
                return View();
            }

            public IActionResult Privacy()
            {
                return View();
            }

            [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
            public IActionResult Error()
            {
                return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }

    }
