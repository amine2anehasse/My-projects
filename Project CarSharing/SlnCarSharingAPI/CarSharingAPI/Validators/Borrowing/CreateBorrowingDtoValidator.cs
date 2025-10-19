using CarSharingAPI.Dto.Borrowing;
using FluentValidation;

namespace CarSharingAPI.Validators.Borrowing
{
    public class CreateBorrowingDtoValidator : AbstractValidator<CreateBorrowingDto>
    {
        public CreateBorrowingDtoValidator()
        {
            RuleFor(x => x.CarId)
                .GreaterThan(0).WithMessage("CarId is required.");

            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("StartDateTime is required.")
                .Must(start => start > DateTime.Now)
                .WithMessage("StartDateTime must be in the future.");

            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("EndDateTime is required.")
                .GreaterThan(x => x.StartTime)
                .WithMessage("EndDateTime must be after StartDateTime.");
        }
    }
}
