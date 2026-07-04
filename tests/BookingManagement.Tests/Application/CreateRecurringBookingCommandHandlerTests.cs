using BookingManagement.Application.Commands.CreateRecurringBooking;
using BookingManagement.Application.Exceptions;
using BookingManagement.Application.Interfaces;
using BookingManagement.Domain.Entities;
using BookingManagement.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace BookingManagement.Tests.Application;

public class CreateRecurringBookingCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IBookingRepository> _bookings = new();
    private readonly Mock<IRepository<RecurringBookingSeries>> _series = new();
    private readonly Mock<IRepository<AuditLog>> _auditLogs = new();
    private readonly CreateRecurringBookingCommandHandler _handler;

    public CreateRecurringBookingCommandHandlerTests()
    {
        _unitOfWork.SetupGet(u => u.Bookings).Returns(_bookings.Object);
        _unitOfWork.SetupGet(u => u.RecurringSeries).Returns(_series.Object);
        _unitOfWork.SetupGet(u => u.AuditLogs).Returns(_auditLogs.Object);
        _handler = new CreateRecurringBookingCommandHandler(_unitOfWork.Object, NullLogger<CreateRecurringBookingCommandHandler>.Instance);
    }

    private static CreateRecurringBookingCommand SuhaibDailyCommand(DateOnly start, DateOnly end) => new(
        "room-101", "Suhaib",
        new TimeOnly(9, 0), new TimeOnly(10, 0),
        RecurrenceFrequency.Daily, 1,
        start, end);

    [Fact]
    public async Task Expands_series_and_commits_inside_a_single_transaction()
    {
        var start = new DateOnly(2026, 7, 6);
        var result = await _handler.Handle(SuhaibDailyCommand(start, start.AddDays(4)), CancellationToken.None);

        result.Count.Should().Be(5);
        result.Bookings.Should().OnlyContain(b => b.RecurringSeriesId == result.SeriesId);
        result.Bookings.Should().OnlyContain(b => b.UserId == "Suhaib" && b.ResourceId == "room-101");
        _bookings.Verify(b => b.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()), Times.Exactly(5));
        _unitOfWork.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.LockResourceAsync("room-101", It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Any_collision_rejects_entire_series()
    {
        var start = new DateOnly(2026, 7, 6);

        _bookings
            .Setup(b => b.HasAnyOverlapAsync("room-101", It.IsAny<IReadOnlyList<(DateTime, DateTime)>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => _handler.Handle(SuhaibDailyCommand(start, start.AddDays(4)), CancellationToken.None);

        await act.Should().ThrowAsync<BookingOverlapException>();
        _bookings.Verify(b => b.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
