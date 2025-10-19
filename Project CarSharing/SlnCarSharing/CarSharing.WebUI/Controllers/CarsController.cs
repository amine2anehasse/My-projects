using CarSharing.Application.Services;
using CarSharing.Domain.Entities;
using CarSharing.WebUI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CarSharing.WebUI.Controllers
{
    public class CarsController : Controller
    {
        private readonly ICarService _carService;
        private readonly UserManager<CustomUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public CarsController(ICarService carService,
                      UserManager<CustomUser> userManager,
                      IWebHostEnvironment environment)
        {
            _carService = carService;
            _userManager = userManager;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var cars = _carService.GetAllCars(); // haalt data uit de database
            return View(cars);
        }

        public async Task<IActionResult> MyCars()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge(); // login gevraagd

            var cars = _carService.GetAllCars()
                                  .Where(c => c.OwnerId == user.Id);

            return View(cars);
        }

        [HttpGet]
        public IActionResult Create()
        {
            // Toont de Add view
            return View("Add", new CarViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);

                // Bestand opslaan
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageFile.FileName;
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(fileStream);
                }

                // Nieuwe Car entiteit vullen
                var car = new Car
                {
                    Brand = model.Brand,
                    Model = model.Type,
                    Year = model.Year,
                    Transmission = model.Transmission,
                    FuelType = model.FuelType,
                    Seats = model.Seats,
                    Description = model.Description,
                    OwnerId = user!.Id,
                    ImageUrl = "/images/" + uniqueFileName
                };

                _carService.Add(car);
                return RedirectToAction(nameof(MyCars));
            }

            return View("Add", model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var car = _carService.GetById(id);
            if (car == null)
                return NotFound();

            var model = new CarViewModel
            {
                Brand = car.Brand,
                Type = car.Model,
                Year = car.Year,
                Transmission = car.Transmission,
                FuelType = car.FuelType,
                Seats = car.Seats,
                Description = car.Description,
                ExistingImageUrl = car.ImageUrl
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CarViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var car = _carService.GetById(id);
            if (car == null)
                return NotFound();

            car.Brand = model.Brand;
            car.Model = model.Type;
            car.Year = model.Year;
            car.Transmission = model.Transmission;
            car.FuelType = model.FuelType;
            car.Seats = model.Seats;
            car.Description = model.Description;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(fileStream);
                }

                car.ImageUrl = "/images/" + uniqueFileName;
            }

            _carService.Update(car);

            return RedirectToAction(nameof(MyCars));
        }

        [HttpGet]
        public IActionResult Details(int id, string? returnUrl)
        {
            var car = _carService.GetById(id);
            if (car == null)
                return NotFound();

            // Save returnUrl (fallback if null)
            ViewBag.ReturnUrl = string.IsNullOrEmpty(returnUrl)
                ? Url.Action("Index", "Cars")
                : returnUrl;

            return View(car);
        }
    }
}