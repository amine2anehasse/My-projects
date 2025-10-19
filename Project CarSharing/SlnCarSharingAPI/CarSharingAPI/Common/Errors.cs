namespace CarSharingAPI.Common
{
    public static class Errors
    {
        public static class Car
        {
            public static readonly Error NotFound = new("Car.NotFound", "Car not found");
        }

        public static class Borrowing
        {
            public static readonly Error NotFound = new("Borrowing.NotFound", "Borrowing not found");
            public static readonly Error NotAuthorized = new("Borrowing.NotAuthorized", "You are not authorized to modify this borrowing");
        }
    }
}
