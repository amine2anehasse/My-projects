using CarSharing.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarSharing.WebUI.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    public class AdminController : Controller
    {
        private readonly IBorrowingService _borrowingService;

        public AdminController(IBorrowingService borrowingService)
        {
            _borrowingService = borrowingService;
        }

        public IActionResult Index()
        {
            var borrowings = _borrowingService.GetAll()
                .OrderByDescending(b => b.StartTime)
                .ToList();

            return View(borrowings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var borrowing = _borrowingService.GetById(id);
            if (borrowing != null && borrowing.StartTime > DateTime.Now)
            {
                _borrowingService.Delete(borrowing);
            }
            return RedirectToAction("Index");
        }
    }
}