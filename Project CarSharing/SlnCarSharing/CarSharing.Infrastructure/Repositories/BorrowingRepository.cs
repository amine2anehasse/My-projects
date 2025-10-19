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
    public class BorrowingRepository : IBorrowingRepository
    {
        private readonly AppDbContext _context;

        public BorrowingRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Borrowing> GetByOwnerId(string ownerId)
        {
            return _context.Borrowings
                .Where(b => b.Car != null && b.Car.OwnerId == ownerId)
                .ToList();
        }

        public IEnumerable<Borrowing> GetByBorrowerId(string borrowerId)
        {
            return _context.Borrowings
                .Where(b => b.BorrowerId == borrowerId)
                .ToList();
        }

        public IEnumerable<Borrowing> GetAll()
        {
            return _context.Borrowings
                .Include(b => b.Car)
                .Include(b => b.Borrower)
                .ToList();
        }

        public Borrowing? GetById(int id)
        {
            return _context.Borrowings
                .Include(b => b.Car)
                .Include(b => b.Borrower)
                .FirstOrDefault(b => b.Id == id);
        }

        public void Add(Borrowing borrowing)
        {
            _context.Borrowings.Add(borrowing);
        }

        public void Update(Borrowing borrowing)
        {
            _context.Borrowings.Update(borrowing);
        }

        public void Delete(Borrowing borrowing)
        {
            _context.Borrowings.Remove(borrowing);
        }
    }
}
