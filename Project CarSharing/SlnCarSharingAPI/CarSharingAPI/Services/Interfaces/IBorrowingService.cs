using CarSharingAPI.Common;
using CarSharingAPI.Dto.Borrowing;

namespace CarSharingAPI.Interfaces
{
    public interface IBorrowingService
    {
        IEnumerable<BorrowingDto> GetMyBorrowings(string type, string userId);
        Result<BorrowingDto> Create(CreateBorrowingDto dto, string userId);
        Result<bool> Accept(int borrowingId, string userId);
        Result<bool> Reject(int borrowingId, string userId);
    }
}
