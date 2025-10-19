using CarSharing.Application.Common.Repositories;
using CarSharing.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSharing.Application.Services
{
    public class CarService : ICarService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CarService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<Car> GetAllCars() => _unitOfWork.Cars.GetAll();

        public IEnumerable<Car> GetByUser(string userId) => _unitOfWork.Cars.GetByUserId(userId);

        public Car? GetById(int id) => _unitOfWork.Cars.GetById(id);

        public void Add(Car car)
        {
            _unitOfWork.Cars.Add(car);
            _unitOfWork.Save();
        }

        public void Update(Car car)
        {
            _unitOfWork.Cars.Update(car);
            _unitOfWork.Save();
        }

        public void Delete(Car car)
        {
            _unitOfWork.Cars.Delete(car);
            _unitOfWork.Save();
        }
    }
}
