using BookingManagement.Application.Commands.CreateRecurringBooking;
using FluentValidation;

namespace BookingManagement.Application.Validators;

public class CreateRecurringBookingCommandValidator : AbstractValidator<CreateRecurringBookingCommand>
{
    public CreateRecurringBookingCommandValidator()
    {
        RuleFor(x => x.ResourceId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Interval).GreaterThanOrEqualTo(1);
        RuleFor(x => x.SeriesEndDate).GreaterThanOrEqualTo(x => x.SeriesStartDate);
        RuleFor(x => x.EndTime).GreaterThan(x => x.StartTime);
    }
}
