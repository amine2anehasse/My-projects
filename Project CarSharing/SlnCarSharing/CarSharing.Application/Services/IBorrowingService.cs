using CarSharing.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSharing.Application.Services
{
    public interface IBorrowingService
    {
        IEnumerable<Borrowing> GetByOwner(string ownerId);
        IEnumerable<Borrowing> GetByBorrower(string borrowerId);
        IEnumerable<Borrowing> GetAll();
        Borrowing? GetById(int id);
        void Add(Borrowing borrowing);
        void Update(Borrowing borrowing);
        void Delete(Borrowing borrowing);
    }
}
