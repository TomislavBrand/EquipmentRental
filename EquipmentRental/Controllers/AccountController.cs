using EquipmentRental.Models;
using EquipmentRental.Services;
using EquipmentRental.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserService userService;

        public AccountController(UserService userService)
        {
            this.userService = userService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await userService.GetUserByLoginAsync(model.Username, model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Невалидно потребителско име или парола");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role!.Name);

            if (user.Role!.Name == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Index", "Equipment");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool usernameExists = await userService.UsernameExistsAsync(model.Username);

            if (usernameExists)
            {
                ModelState.AddModelError("Username", "Потребителското име вече съществува");
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                Password = model.Password,
                FirstName = model.FirstName,
                LastName = model.LastName,
                RoleId = 2
            };

            await userService.AddUserAsync(user);

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}