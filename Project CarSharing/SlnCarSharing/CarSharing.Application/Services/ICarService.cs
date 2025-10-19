using CarSharing.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSharing.Application.Services
{
    public interface ICarService
    {
        IEnumerable<Car> GetAllCars();
        IEnumerable<Car> GetByUser(string userId);
        Car? GetById(int id);
        void Add(Car car);
        void Update(Car car);
        void Delete(Car car);
    }
}
