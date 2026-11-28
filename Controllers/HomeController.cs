using FlowerShop2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FlowerShop2.Controllers
{
    public class HomeController : Controller
    {
        // Главная / Каталог
        public IActionResult Index()
        {
            return View();
        }

        // Вход в аккаунт
        public IActionResult Login()
        {
            return View();
        }

        // Регистрация
        public IActionResult Register()
        {
            return View();
        }

        // Конструктор букета
        public IActionResult Constructor()
        {
            return View();
        }

        // Корзина
        public IActionResult Cart()
        {
            return View();
        }

        // История заказов
        public IActionResult Orders()
        {
            return View();
        }

        // Детали заказа
        public IActionResult OrderDetails(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }
        // Панель администратора
        public IActionResult Admin()
        {
            return View();
        }

        // Управление заказами (админ)
        public IActionResult AdminOrders()
        {
            return View();
        }

        // Управление товарами (админ)
        public IActionResult AdminProducts()
        {
            return View();
        }

        // Управление пользователями (админ)
        public IActionResult AdminUsers()
        {
            return View();
        }
        // Панель менеджера
        public IActionResult ManagerPanel()
        {
            if (HttpContext.Session.GetString("UserRole") != "Manager")
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        // Детальная страница товара
        public IActionResult ProductDetails(int id)
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string login, string password)
        {
            if (login == "admin" && password == "admin123")
            {
                HttpContext.Session.SetString("UserRole", "Admin");
                HttpContext.Session.SetString("UserLogin", "admin");
                return RedirectToAction("Admin");
            }
            else if (login == "manager" && password == "manager123")
            {
                HttpContext.Session.SetString("UserRole", "Manager");
                HttpContext.Session.SetString("UserLogin", "manager");
                return RedirectToAction("ManagerPanel");  
            }
            else if (!string.IsNullOrEmpty(login) && !string.IsNullOrEmpty(password))
            {
                HttpContext.Session.SetString("UserRole", "Client");
                HttpContext.Session.SetString("UserLogin", login);
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Error = "Неверный логин или пароль";
                return View();
            }
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

