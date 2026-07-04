using BookingManagement.Application.Commands.CancelBooking;
using FluentValidation;

namespace BookingManagement.Application.Validators;

public class CancelBookingCommandValidator : AbstractValidator<CancelBookingCommand>
{
    public CancelBookingCommandValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
    }
}
