using CarSharing.Application.Common.Repositories;
using CarSharing.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CarSharing.Application.Services
{
    public class BorrowingService : IBorrowingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BorrowingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<Borrowing> GetByOwner(string ownerId)
        {
            // Haal alle borrowings en alle cars op
            var borrowings = _unitOfWork.Borrowings.GetAll().ToList();
            var cars = _unitOfWork.Cars.GetAll().ToList();
            var users = _unitOfWork.Users.GetAll().ToList();

            // Join lokaal in-memory (LINQ to Objects)
            var result = borrowings
                .Where(b => cars.Any(c => c.Id == b.CarId && c.OwnerId == ownerId))
                .Select(b =>
                {
                    b.Car = cars.First(c => c.Id == b.CarId);
                    b.Borrower = users.FirstOrDefault(u => u.Id == b.BorrowerId);
                    return b;
                })
                .OrderByDescending(b => b.StartTime)
                .ToList();

            return result;
        }

        public IEnumerable<Borrowing> GetByBorrower(string borrowerId)
        {
            // Zorg dat Borrower en Car mee ingeladen worden
            return _unitOfWork.Borrowings.GetAll()
                .Where(b => b.BorrowerId == borrowerId)
                .Select(b => new Borrowing
                {
                    Id = b.Id,
                    CarId = b.CarId,
                    BorrowerId = b.BorrowerId,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    Message = b.Message,
                    Status = b.Status,
                    Car = _unitOfWork.Cars.GetById(b.CarId),
                    Borrower = _unitOfWork.Users.GetById(b.BorrowerId)
                })
                .ToList();
        }

        public IEnumerable<Borrowing> GetAll() => _unitOfWork.Borrowings.GetAll();

        public Borrowing? GetById(int id)
        {
            return _unitOfWork.Borrowings
                .GetAll()
                .AsQueryable()
                .Include(b => b.Car)
                .Include(b => b.Borrower)
                .FirstOrDefault(b => b.Id == id);
        }

        public void Add(Borrowing borrowing)
        {
            _unitOfWork.Borrowings.Add(borrowing);
            _unitOfWork.Save();
        }

        public void Update(Borrowing borrowing)
        {
            _unitOfWork.Borrowings.Update(borrowing);
            _unitOfWork.Save();
        }

        public void Delete(Borrowing borrowing)
        {
            _unitOfWork.Borrowings.Delete(borrowing);
            _unitOfWork.Save();
        }
    }
}
