namespace CarSharingAPI.Dto.Borrowing
{
    public class CreateBorrowingDto
    {
        public int CarId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Message { get; set; }
    }
}
