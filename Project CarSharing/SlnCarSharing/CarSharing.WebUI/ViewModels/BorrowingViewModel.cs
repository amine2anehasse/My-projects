using System.ComponentModel.DataAnnotations;

namespace CarSharing.WebUI.ViewModels
{
    public class BorrowingViewModel : IValidatableObject
    {
        public int CarId { get; set; }
        public string CarName { get; set; } = default!;

        [Required(ErrorMessage = "Starttijdstip is verplicht")]
        [DataType(DataType.DateTime)]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Eindtijdstip is verplicht")]
        [DataType(DataType.DateTime)]
        public DateTime EndTime { get; set; }

        public string? Message { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Starttijdstip moet in de toekomst liggen
            if (StartTime <= DateTime.Now)
            {
                yield return new ValidationResult(
                    "Het starttijdstip moet in de toekomst liggen.",
                    new[] { nameof(StartTime) });
            }

            // Eindtijdstip moet in de toekomst liggen
            if (EndTime <= DateTime.Now)
            {
                yield return new ValidationResult(
                    "Het eindtijdstip moet in de toekomst liggen.",
                    new[] { nameof(EndTime) });
            }

            // Eindtijdstip moet later zijn dan starttijdstip
            if (EndTime <= StartTime)
            {
                yield return new ValidationResult(
                    "Het eindtijdstip moet na het begintijdstip liggen.",
                    new[] { nameof(EndTime) });
            }
        }
    }
}
