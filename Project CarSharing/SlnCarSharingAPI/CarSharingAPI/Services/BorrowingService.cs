using CarSharingAPI.Common;
using CarSharingAPI.Data;
using CarSharingAPI.Dto.Borrowing;
using CarSharingAPI.Entities;
using CarSharingAPI.Interfaces;

namespace CarSharingAPI.Services
{
    public class BorrowingService : IBorrowingService
    {
        private readonly AppDbContext _context;

        public BorrowingService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<BorrowingDto> GetMyBorrowings(string type, string userId)
        {
            var query = _context.Borrowings.AsQueryable();

            if (type == "incoming")
            {
                var carIds = _context.Cars
                    .Where(c => c.OwnerId == userId)
                    .Select(c => c.Id);

                query = query.Where(b => carIds.Contains(b.CarId));
            }
            else if (type == "outgoing")
            {
                query = query.Where(b => b.BorrowerId == userId);
            }

            return query
                .OrderByDescending(b => b.StartTime)
                .Select(b => new BorrowingDto
                {
                    Id = b.Id,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    Status = (int)b.Status,
                    CarId = b.CarId,
                    Message = b.Message,
                    BorrowerId = b.BorrowerId
                })
                .ToList();
        }

        public Result<BorrowingDto> Create(CreateBorrowingDto dto, string userId)
        {
            var car = _context.Cars.Find(dto.CarId);
            if (car == null)
                return Result<BorrowingDto>.Failure(Errors.Car.NotFound);

            if (car.OwnerId == userId)
                return Result<BorrowingDto>.Failure(new Error("Borrowing.SelfLend", "You cannot borrow your own car."));

            if (dto.StartTime <= DateTime.Now)
                return Result<BorrowingDto>.Failure(new Error("Borrowing.InvalidStartDate", "Start date must be in the future."));
            if (dto.EndTime <= dto.StartTime)
                return Result<BorrowingDto>.Failure(new Error("Borrowing.InvalidEndDate", "End date must be after start date."));

            var borrowing = new Borrowing
            {
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Message = dto.Message,
                CarId = dto.CarId,
                BorrowerId = userId,
                Status = BorrowingStatus.Pending
            };

            _context.Borrowings.Add(borrowing);
            _context.SaveChanges();

            var resultDto = new BorrowingDto
            {
                Id = borrowing.Id,
                StartTime = borrowing.StartTime,
                EndTime = borrowing.EndTime,
                Status = (int)borrowing.Status,
                CarId = borrowing.CarId,
                Message = borrowing.Message,
                BorrowerId = borrowing.BorrowerId
            };

            return Result<BorrowingDto>.Success(resultDto);
        }

        public Result<bool> Accept(int borrowingId, string userId)
        {
            var borrowing = _context.Borrowings.Find(borrowingId);
            if (borrowing == null)
                return Result<bool>.Failure(Errors.Borrowing.NotFound);

            var car = _context.Cars.Find(borrowing.CarId);
            if (car == null || car.OwnerId != userId)
                return Result<bool>.Failure(Errors.Borrowing.NotAuthorized);

            borrowing.Status = BorrowingStatus.Accepted;
            _context.SaveChanges();

            return Result<bool>.Success(true);
        }

        public Result<bool> Reject(int borrowingId, string userId)
        {
            var borrowing = _context.Borrowings.Find(borrowingId);
            if (borrowing == null)
                return Result<bool>.Failure(Errors.Borrowing.NotFound);

            var car = _context.Cars.Find(borrowing.CarId);
            if (car == null || car.OwnerId != userId)
                return Result<bool>.Failure(Errors.Borrowing.NotAuthorized);

            borrowing.Status = BorrowingStatus.Rejected;
            _context.SaveChanges();

            return Result<bool>.Success(true);
        }
    }
}
