using CarSharing.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSharing.Application.Services
{
    public interface IUserService
    {
        CustomUser? GetById(string id);
        IEnumerable<CustomUser> GetAll();
    }
}
