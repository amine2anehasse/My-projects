using CarSharing.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarSharing.Domain.Entities
{
    public class Car
    {
        public int Id { get; set; }

        public string Brand { get; set; } = default!;
        public string Model { get; set; } = default!;
        public int Year { get; set; }
        public Transmission Transmission { get; set; }
        public FuelType FuelType { get; set; }
        public string ImageUrl { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int Seats { get; set; }
        [ForeignKey("OwnerId")]
        public string OwnerId { get; set; } = default!;
        public CustomUser? Owner { get; set; }
        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    }
}
