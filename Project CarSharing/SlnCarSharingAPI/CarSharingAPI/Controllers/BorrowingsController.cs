using CarSharingAPI.Data;
using CarSharingAPI.Dto.Borrowing;
using CarSharingAPI.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarSharingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BorrowingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BorrowingsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("me/{type}")]
        public IActionResult GetMyBorrowings(string type)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            IQueryable<Borrowing> borrowings = _context.Borrowings.AsQueryable();

            if (type == "incoming")
            {
                var carIds = _context.Cars.Where(c => c.OwnerId == userId).Select(c => c.Id);
                borrowings = borrowings.Where(b => carIds.Contains(b.CarId));
            }
            else if (type == "outgoing")
            {
                borrowings = borrowings.Where(b => b.BorrowerId == userId);
            }

            return Ok(borrowings.Select(b => new BorrowingDto
            {
                Id = b.Id,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                Status = (int)b.Status,
                CarId = b.CarId,
                Message = b.Message,
                BorrowerId = b.BorrowerId
            }).ToList());
        }

        [HttpPost]
        public IActionResult Create(CreateBorrowingDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var car = _context.Cars.Find(dto.CarId);

            if (car == null) return NotFound("Car not found");
            if (car.OwnerId == userId) return BadRequest("Je kan je eigen auto niet lenen.");
            if (dto.StartTime <= DateTime.Now) return BadRequest("Starttijd moet in de toekomst liggen");
            if (dto.EndTime <= dto.StartTime) return BadRequest("Eindtijd moet na starttijd liggen");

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
            return Ok(new { id = borrowing.Id });
        }

        [HttpPut("{id}/accept")]
        public IActionResult Accept(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var borrowing = _context.Borrowings.Find(id);
            if (borrowing == null) return NotFound();

            var car = _context.Cars.Find(borrowing.CarId);
            if (car.OwnerId != userId) return Forbid();

            borrowing.Status = BorrowingStatus.Accepted;
            _context.SaveChanges();
            return Ok();
        }

        [HttpDelete("{id}/reject")]
        public IActionResult Reject(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var borrowing = _context.Borrowings.Find(id);
            if (borrowing == null) return NotFound();

            var car = _context.Cars.Find(borrowing.CarId);
            if (car.OwnerId != userId) return Forbid();

            borrowing.Status = BorrowingStatus.Rejected;
            _context.SaveChanges();
            return Ok();
        }
    }
}
