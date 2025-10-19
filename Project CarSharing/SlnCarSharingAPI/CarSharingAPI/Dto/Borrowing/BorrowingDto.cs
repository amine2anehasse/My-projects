namespace CarSharingAPI.Dto.Borrowing
{
    public class BorrowingDto
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Status { get; set; }
        public int CarId { get; set; }
        public string? Message { get; set; }
        public string BorrowerId { get; set; }
    }
}
