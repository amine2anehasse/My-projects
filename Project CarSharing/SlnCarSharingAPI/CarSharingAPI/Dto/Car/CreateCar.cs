namespace CarSharingAPI.Dto.Car
{
    public class CreateCar
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public int Seats { get; set; }
        public int FuelType { get; set; }
        public int Transmission { get; set; }
    }
}
