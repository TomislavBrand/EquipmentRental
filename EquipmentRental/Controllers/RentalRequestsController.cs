using EquipmentRental.Models;
using EquipmentRental.Services;
using EquipmentRental.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.Controllers
{
    public class RentalRequestsController : Controller
    {
        private readonly RentalRequestService rentalRequestService;
        private readonly EquipmentService equipmentService;

        public RentalRequestsController(
            RentalRequestService rentalRequestService,
            EquipmentService equipmentService)
        {
            this.rentalRequestService = rentalRequestService;
            this.equipmentService = equipmentService;
        }

        private bool IsLogged()
        {
            return HttpContext.Session.GetInt32("UserId") != null;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (!IsLogged())
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new RentalRequestCreateViewModel
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                EquipmentItems = await equipmentService.GetAvailableAsync()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RentalRequestCreateViewModel model)
        {
            if (!IsLogged())
            {
                return RedirectToAction("Login", "Account");
            }

            var selectedItems = model.Quantities
                .Where(q => q.Value > 0)
                .ToList();

            if (!selectedItems.Any())
            {
                ModelState.AddModelError("", "Изберете поне един артикул.");
            }

            if (model.EndDate < model.StartDate)
            {
                ModelState.AddModelError("", "Крайната дата не може да е преди началната.");
            }

            if (!ModelState.IsValid)
            {
                model.EquipmentItems = await equipmentService.GetAvailableAsync();
                return View(model);
            }

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var request = new RentalRequest
            {
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Comment = model.Comment,
                Status = "В изчакване",
                UserId = userId
            };

            await rentalRequestService.AddRequestAsync(request);

            foreach (var selected in selectedItems)
            {
                var equipment = await equipmentService.GetByIdAsync(selected.Key);

                if (equipment == null)
                {
                    continue;
                }

                if (selected.Value > equipment.AvailableQuantity)
                {
                    ModelState.AddModelError("", $"Заявеното количество за {equipment.Name} е по-голямо от наличното.");

                    model.EquipmentItems = await equipmentService.GetAvailableAsync();
                    return View(model);
                }

                var requestItem = new RentalRequestItem
                {
                    RentalRequestId = request.Id,
                    EquipmentItemId = selected.Key,
                    Quantity = selected.Value
                };

                await rentalRequestService.AddRequestItemAsync(requestItem);
            }

            return RedirectToAction("MyRequests");
        }

        public async Task<IActionResult> MyRequests()
        {
            if (!IsLogged())
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var requests = await rentalRequestService.GetUserRequestsAsync(userId);

            return View(requests);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsLogged())
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var request = await rentalRequestService.GetUserRequestByIdAsync(id, userId);

            if (request == null || request.Status != "В изчакване")
            {
                return RedirectToAction("MyRequests");
            }

            await rentalRequestService.DeleteRequestAsync(request);

            return RedirectToAction("MyRequests");
        }

        public async Task<IActionResult> AdminIndex()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var requests = await rentalRequestService.GetAllRequestsAsync();

            return View(requests);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id, string status)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var request = await rentalRequestService.GetByIdAsync(id);

            if (request == null)
            {
                return RedirectToAction("AdminIndex");
            }

            if (status == "Одобрена" && request.Status != "Одобрена")
            {
                bool success = await rentalRequestService.ApproveRequestAsync(request);

                if (!success)
                {
                    TempData["Error"] = "Няма достатъчно налично количество за одобряване на заявката.";
                    return RedirectToAction("AdminIndex");
                }
            }
            else
            {
                request.Status = status;
                await rentalRequestService.SaveChangesAsync();
            }

            return RedirectToAction("AdminIndex");
        }
    }
}