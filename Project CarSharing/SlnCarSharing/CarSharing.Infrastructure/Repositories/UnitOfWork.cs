using CarSharing.Application.Common.Repositories;
using CarSharing.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSharing.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private readonly ICarRepository _carRepository;
        private readonly IBorrowingRepository _borrowingRepository;
        private readonly IUserRepository _userRepository;

        public ICarRepository Cars => _carRepository;
        public IBorrowingRepository Borrowings => _borrowingRepository;
        public IUserRepository Users => _userRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            _carRepository = new CarRepository(context);
            _borrowingRepository = new BorrowingRepository(context);
            _userRepository = new UserRepository(context);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
