using CarSharing.Application.Services;
using CarSharing.Domain.Entities;
using CarSharing.WebUI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CarSharing.WebUI.Controllers
{
    [Authorize]
    public class BorrowingsController : Controller
    {
        private readonly IBorrowingService _borrowingService;
        private readonly ICarService _carService;
        private readonly UserManager<CustomUser> _userManager;

        public BorrowingsController(
            IBorrowingService borrowingService,
            ICarService carService,
            UserManager<CustomUser> userManager)
        {
            _borrowingService = borrowingService;
            _carService = carService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int carId)
        {
            var car = _carService.GetById(carId);
            if (car == null)
                return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if (car.OwnerId == currentUser!.Id)
                return BadRequest("Je kan je eigen wagen niet lenen.");

            var vm = new BorrowingViewModel
            {
                CarId = car.Id,
                CarName = $"{car.Brand} {car.Model}"
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BorrowingViewModel model)
        {
            // If validation fails, print the errors and return the same view
            if (!ModelState.IsValid)
            {
                // Debug log all validation errors
                foreach (var kvp in ModelState)
                {
                    foreach (var err in kvp.Value.Errors)
                    {
                        Console.WriteLine($"{kvp.Key}: {err.ErrorMessage}");
                    }
                }

                return View(model);
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Challenge();

            var borrowing = new Borrowing
            {
                CarId = model.CarId,
                BorrowerId = currentUser.Id,
                StartTime = model.StartTime,
                EndTime = model.EndTime,
                Message = model.Message,
                Status = Domain.Enums.BorrowingStatus.Pending
            };

            _borrowingService.Add(borrowing);

            return RedirectToAction("Index", "Cars");
        }

        [Authorize]
        public async Task<IActionResult> Incoming()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Challenge();

            // Alle aanvragen voor auto's van de huidige gebruiker
            var borrowings = _borrowingService
                .GetByOwner(currentUser.Id) // dit moet je service al ondersteunen
                .OrderByDescending(b => b.StartTime)
                .ToList();

            return View(borrowings);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string actionType)
        {
            var borrowing = _borrowingService.GetById(id);
            if (borrowing == null)
                return NotFound();

            // Alleen aanvragen in de toekomst mogen aangepast worden
            if (borrowing.StartTime <= DateTime.Now)
                return BadRequest("Je kan geen aanvraag aanpassen die al gestart is.");

            if (actionType == "accept")
                borrowing.Status = Domain.Enums.BorrowingStatus.Accepted;
            else if (actionType == "reject")
                borrowing.Status = Domain.Enums.BorrowingStatus.Rejected;

            _borrowingService.Update(borrowing);

            return RedirectToAction("Incoming");
        }

        [HttpGet]
        public async Task<IActionResult> Outgoing()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Challenge();

            // Alle aanvragen van deze gebruiker
            var borrowings = _borrowingService
                .GetByBorrower(currentUser.Id)
                .OrderByDescending(b => b.StartTime)
                .ToList();

            return View(borrowings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var borrowing = _borrowingService.GetById(id);
            if (borrowing == null)
                return NotFound();

            // Alleen verwijderen als de startdatum nog niet gepasseerd is
            if (borrowing.StartTime <= DateTime.Now)
                return BadRequest("Je kan een lopende of voorbije aanvraag niet annuleren.");

            _borrowingService.Delete(borrowing);

            return RedirectToAction("Outgoing");
        }
    }
}