using BookingManagement.Application.Commands.CancelBooking;
using BookingManagement.Application.Commands.CreateBooking;
using BookingManagement.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace BookingManagement.Tests.Application;

public class ValidatorTests
{
    private readonly CreateBookingCommandValidator _createValidator = new();
    private readonly CancelBookingCommandValidator _cancelValidator = new();

    private static DateTime Utc(int hour) => new(2026, 7, 3, hour, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_rejects_non_utc_start()
    {
        var local = new DateTime(2026, 7, 3, 9, 0, 0, DateTimeKind.Local);
        _createValidator.TestValidate(new CreateBookingCommand("room-101", "Suhaib", local, Utc(10)))
            .ShouldHaveValidationErrorFor(x => x.StartDateTime);
    }

    [Fact]
    public void Create_rejects_end_before_or_equal_to_start()
    {
        _createValidator.TestValidate(new CreateBookingCommand("room-101", "Suhaib", Utc(10), Utc(10)))
            .ShouldHaveValidationErrorFor(x => x.EndDateTime);
    }

    [Fact]
    public void Create_rejects_empty_resource_and_user()
    {
        var result = _createValidator.TestValidate(new CreateBookingCommand("", "", Utc(9), Utc(10)));
        result.ShouldHaveValidationErrorFor(x => x.ResourceId);
        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }

    [Fact]
    public void Cancel_rejects_empty_booking_id()
    {
        _cancelValidator.TestValidate(new CancelBookingCommand(Guid.Empty))
            .ShouldHaveValidationErrorFor(x => x.BookingId);
    }
}
