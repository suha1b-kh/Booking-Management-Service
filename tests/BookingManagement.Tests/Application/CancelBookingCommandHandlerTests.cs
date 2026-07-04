using BookingManagement.Application.Commands.CancelBooking;
using BookingManagement.Application.Exceptions;
using BookingManagement.Application.Interfaces;
using BookingManagement.Domain.Entities;
using BookingManagement.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace BookingManagement.Tests.Application;

public class CancelBookingCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IBookingRepository> _bookings = new();
    private readonly Mock<IRepository<AuditLog>> _auditLogs = new();
    private readonly CancelBookingCommandHandler _handler;

    private static readonly DateTime Today = DateTime.UtcNow.Date;

    public CancelBookingCommandHandlerTests()
    {
        _unitOfWork.SetupGet(u => u.Bookings).Returns(_bookings.Object);
        _unitOfWork.SetupGet(u => u.AuditLogs).Returns(_auditLogs.Object);
        _handler = new CancelBookingCommandHandler(_unitOfWork.Object, NullLogger<CancelBookingCommandHandler>.Instance);
    }

    private static Booking SuhaibBooking() => new(
        "room-101", "Suhaib",
        Today.AddHours(9),
        Today.AddHours(10));

    [Fact]
    public async Task Cancels_the_booking_and_writes_an_audit_row()
    {
        var booking = SuhaibBooking();
        _bookings.Setup(b => b.GetByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);

        await _handler.Handle(new CancelBookingCommand(booking.Id), CancellationToken.None);

        booking.Status.Should().Be(BookingStatus.Cancelled);
        booking.CancelledAt.Should().NotBeNull();

        _auditLogs.Verify(a => a.AddAsync(
            It.Is<AuditLog>(l => l.Action == AuditAction.Cancelled && l.EntityId == booking.Id),
            It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Throws_when_the_booking_does_not_exist()
    {
        _bookings.Setup(b => b.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Booking?)null);

        var act = () => _handler.Handle(new CancelBookingCommand(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Cancelling_an_already_cancelled_booking_is_idempotent()
    {
        var booking = SuhaibBooking();
        booking.Cancel();
        _bookings.Setup(b => b.GetByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);

        await _handler.Handle(new CancelBookingCommand(booking.Id), CancellationToken.None);

        _auditLogs.Verify(a => a.AddAsync(It.IsAny<AuditLog>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
