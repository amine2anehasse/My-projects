using FluentValidation;
using CarSharingAPI.Dto.Car;

namespace CarSharingAPI.Validators.Car
{
    public class CreateCarDtoValidator : AbstractValidator<CreateCar>
    {
        public CreateCarDtoValidator()
        {
            RuleFor(x => x.Brand)
                .NotEmpty().WithMessage("Brand is required.")
                .MaximumLength(50);

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Model is required.")
                .MaximumLength(50);

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.");

            RuleFor(x => x.Year)
                .GreaterThanOrEqualTo(1900).WithMessage("Year must be >= 1900");

            RuleFor(x => x.Seats)
                .GreaterThanOrEqualTo(2).WithMessage("Seats must be >= 2");
        }
    }
}
