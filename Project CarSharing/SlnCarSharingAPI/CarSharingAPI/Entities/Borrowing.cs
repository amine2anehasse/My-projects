namespace CarSharingAPI.Entities
{
    public enum BorrowingStatus { Pending, Accepted, Rejected }

    public class Borrowing
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public BorrowingStatus Status { get; set; }
        public string? Message { get; set; }

        public int CarId { get; set; }
        public string BorrowerId { get; set; }
    }
}
