using CarSharing.Application.Common.Repositories;
using CarSharing.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSharing.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public CustomUser? GetById(string id) => _unitOfWork.Users.GetById(id);

        public IEnumerable<CustomUser> GetAll() => _unitOfWork.Users.GetAll();
    }
}
