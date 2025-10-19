using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSharing.Application.Common.Repositories
{
    public interface IUnitOfWork
    {
        ICarRepository Cars { get; }
        IBorrowingRepository Borrowings { get; }
        IUserRepository Users { get; }

        void Save();
    }
}
