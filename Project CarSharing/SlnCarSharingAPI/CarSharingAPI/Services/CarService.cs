using CarSharingAPI.Common;
using CarSharingAPI.Data;
using CarSharingAPI.Dto.Car;
using CarSharingAPI.Entities;
using CarSharingAPI.Interfaces;

namespace CarSharingAPI.Services
{
    public class CarService : ICarService
    {
        private readonly AppDbContext _context;

        public CarService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<CarListDto> GetAll()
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

        public Result<CarListDto> GetById(int id)
        {
            var car = _context.Cars.Find(id);
            if (car == null)
                return Result<CarListDto>.Failure(Errors.Car.NotFound);

            var dto = new CarListDto
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                Description = car.Description,
                Year = car.Year,
                Seats = car.Seats,
                FuelType = (int)car.FuelType,
                Transmission = (int)car.Transmission,
                OwnerId = car.OwnerId
            };

            return Result<CarListDto>.Success(dto);
        }

        public Result<CarListDto> Create(CreateCar dto, string ownerId)
        {
            var car = new Car
            {
                Brand = dto.Brand,
                Model = dto.Model,
                Description = dto.Description,
                Year = dto.Year,
                Seats = dto.Seats,
                FuelType = (FuelType)dto.FuelType,
                Transmission = (Transmission)dto.Transmission,
                OwnerId = ownerId
            };

            _context.Cars.Add(car);
            _context.SaveChanges();

            var result = new CarListDto
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                Description = car.Description,
                Year = car.Year,
                Seats = car.Seats,
                FuelType = (int)car.FuelType,
                Transmission = (int)car.Transmission,
                OwnerId = car.OwnerId
            };

            return Result<CarListDto>.Success(result);
        }
    }
}
