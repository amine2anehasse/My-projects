using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarSharing.Domain.Entities;

namespace CarSharing.Application.Common.Repositories
{
    public interface IBorrowingRepository
    {
        IEnumerable<Borrowing> GetByOwnerId(string ownerId);
        IEnumerable<Borrowing> GetByBorrowerId(string borrowerId);
        IEnumerable<Borrowing> GetAll();
        Borrowing? GetById(int id);
        void Add(Borrowing borrowing);
        void Update(Borrowing borrowing);
        void Delete(Borrowing borrowing);
    }
}
