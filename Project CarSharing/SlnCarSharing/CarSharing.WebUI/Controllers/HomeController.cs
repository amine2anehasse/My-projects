using System.Diagnostics;
using CarSharing.WebUI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CarSharing.WebUI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}