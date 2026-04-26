using EquipmentRental.Models;
using EquipmentRental.Services;
using EquipmentRental.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly EquipmentService equipmentService;

        public EquipmentController(EquipmentService equipmentService)
        {
            this.equipmentService = equipmentService;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        private bool IsLogged()
        {
            return HttpContext.Session.GetInt32("UserId") != null;
        }

        public async Task<IActionResult> Index(string? search)
        {
            if (!IsLogged())
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Search = search;

            var equipment = await equipmentService.SearchAsync(search);
            return View(equipment);
        }

        public async Task<IActionResult> AdminIndex()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var equipment = await equipmentService.GetAllAsync();
            return View(equipment);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EquipmentViewModel model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var item = new EquipmentItem
            {
                Name = model.Name,
                Description = model.Description,
                AvailableQuantity = model.AvailableQuantity,
                ImageUrl = model.ImageUrl,
                Condition = model.Condition
            };

            await equipmentService.AddAsync(item);

            return RedirectToAction("AdminIndex");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var item = await equipmentService.GetByIdAsync(id);

            if (item == null)
            {
                return RedirectToAction("AdminIndex");
            }

            var model = new EquipmentViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                AvailableQuantity = item.AvailableQuantity,
                ImageUrl = item.ImageUrl,
                Condition = item.Condition
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EquipmentViewModel model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var item = await equipmentService.GetByIdAsync(model.Id);

            if (item == null)
            {
                return RedirectToAction("AdminIndex");
            }

            item.Name = model.Name;
            item.Description = model.Description;
            item.AvailableQuantity = model.AvailableQuantity;
            item.ImageUrl = model.ImageUrl;
            item.Condition = model.Condition;

            await equipmentService.SaveChangesAsync();

            return RedirectToAction("AdminIndex");
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var item = await equipmentService.GetByIdAsync(id);

            if (item == null)
            {
                return RedirectToAction("AdminIndex");
            }

            await equipmentService.DeleteAsync(item);

            return RedirectToAction("AdminIndex");
        }
    }
}