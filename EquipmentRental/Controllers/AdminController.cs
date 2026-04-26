using EquipmentRental.Services;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserService userService;
        private readonly EquipmentService equipmentService;
        private readonly RentalRequestService rentalRequestService;

        public AdminController(
            UserService userService,
            EquipmentService equipmentService,
            RentalRequestService rentalRequestService)
        {
            this.userService = userService;
            this.equipmentService = equipmentService;
            this.rentalRequestService = rentalRequestService;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.UsersCount = await userService.GetUsersCountAsync();
            ViewBag.EquipmentCount = await equipmentService.GetEquipmentCountAsync();
            ViewBag.RequestsCount = await rentalRequestService.GetRequestsCountAsync();
            ViewBag.PendingRequestsCount = await rentalRequestService.GetPendingRequestsCountAsync();

            return View();
        }
    }
}