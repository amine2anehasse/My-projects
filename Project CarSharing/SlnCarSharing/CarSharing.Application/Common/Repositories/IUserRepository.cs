using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarSharing.Domain.Entities;

namespace CarSharing.Application.Common.Repositories
{
    public interface IUserRepository
    {
        CustomUser? GetById(string userId);
        IEnumerable<CustomUser> GetAll();
    }
}
