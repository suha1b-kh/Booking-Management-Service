using BookingManagement.Application.Commands.CreateBooking;
using FluentValidation;

namespace BookingManagement.Application.Validators;

public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.ResourceId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();

        RuleFor(x => x.StartDateTime)
            .Must(BeUtc).WithMessage("StartDateTime must be in UTC.");

        RuleFor(x => x.EndDateTime)
            .Must(BeUtc).WithMessage("EndDateTime must be in UTC.")
            .GreaterThan(x => x.StartDateTime).WithMessage("EndDateTime must be after StartDateTime.");
    }

    private static bool BeUtc(DateTime value) => value.Kind == DateTimeKind.Utc;
}
