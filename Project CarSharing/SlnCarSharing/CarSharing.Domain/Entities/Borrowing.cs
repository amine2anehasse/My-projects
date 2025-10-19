using CarSharing.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSharing.Domain.Entities
{
    public class Borrowing
    {
        public int Id { get; set; }

        [ForeignKey("CarId")]
        public int CarId { get; set; }
        public Car? Car { get; set; }
        public string BorrowerId { get; set; } = default!;
        public CustomUser? Borrower { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Message { get; set; }
        public BorrowingStatus Status { get; set; } = BorrowingStatus.Pending;
    }
}
