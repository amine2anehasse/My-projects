using CarSharing.Application.Common.Repositories;
using CarSharing.Domain.Entities;
using CarSharing.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSharing.Infrastructure.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly AppDbContext _context;

        public CarRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Car> GetAll()
        {
            return _context.Cars
                .Include(c => c.Owner)
                .ToList();
        }

        public Car? GetById(int id) =>
            _context.Cars
                .Include(c => c.Owner)
                .FirstOrDefault(c => c.Id == id);


        public IEnumerable<Car> GetByUserId(string userId) =>
            _context.Cars.Where(c => c.OwnerId == userId).ToList();

        public void Add(Car car) => _context.Cars.Add(car);

        public void Update(Car car) => _context.Cars.Update(car);

        public void Delete(Car car) => _context.Cars.Remove(car);
    }
}
