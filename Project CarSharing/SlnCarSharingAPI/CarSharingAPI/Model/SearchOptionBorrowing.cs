namespace CarSharingAPI.Model
{
    public class SearchOptionBorrowing
    {
        public DateTime? StartAfter { get; set; }
        public DateTime? EndBefore { get; set; }
        public int? Status { get; set; } 
    }
}
