using CarSharing.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CarSharing.WebUI.ViewModels
{
    public class CarViewModel
    {
        [Required(ErrorMessage = "Merk is verplicht")]
        public string Brand { get; set; } = default!;

        [Required(ErrorMessage = "Type is verplicht")]
        public string Type { get; set; } = default!;

        [Required]
        [Range(1900, 2100, ErrorMessage = "Bouwjaar moet groter zijn dan 1900")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Transmissie is verplicht")]
        public Transmission Transmission { get; set; }

        [Required(ErrorMessage = "Brandstof is verplicht")]
        public FuelType FuelType { get; set; }

        [Required(ErrorMessage = "Aantal zetels is verplicht")]
        [Range(2, 20, ErrorMessage = "Aantal zetels kan niet kleiner zijn dan 2")]
        public int Seats { get; set; }

        [Required(ErrorMessage = "Beschrijving is verplicht")]
        public string Description { get; set; } = default!;

        // Bestand uploaden bij toevoegen
        public IFormFile? ImageFile { get; set; }

        // Voor edit, als er al een afbeelding is
        public string? ExistingImageUrl { get; set; }
    }
}
