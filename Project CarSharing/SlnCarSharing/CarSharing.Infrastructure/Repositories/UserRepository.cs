using CarSharing.Application.Common.Repositories;
using CarSharing.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarSharing.Domain.Entities;

namespace CarSharing.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public CustomUser? GetById(string userId)
        {
            return _context.Users.Find(userId);
        }

        public IEnumerable<CustomUser> GetAll()
        {
            return _context.Users.ToList();
        }
    }
}
