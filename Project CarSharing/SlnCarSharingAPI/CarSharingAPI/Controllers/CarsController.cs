using CarSharingAPI.Data;
using CarSharingAPI.Dto.Car;
using CarSharingAPI.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarSharingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CarsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CarsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IEnumerable<CarListDto> GetAllCars()
        {
            return _context.Cars.Select(c => new CarListDto
            {
                Id = c.Id,
                Brand = c.Brand,
                Model = c.Model,
                Description = c.Description,
                Year = c.Year,
                Seats = c.Seats,
                FuelType = (int)c.FuelType,
                Transmission = (int)c.Transmission,
                OwnerId = c.OwnerId
            }).ToList();
        }
    }
}
