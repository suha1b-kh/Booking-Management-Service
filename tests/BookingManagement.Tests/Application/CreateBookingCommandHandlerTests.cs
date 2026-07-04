using BookingManagement.Application.Commands.CreateBooking;
using BookingManagement.Application.Exceptions;
using BookingManagement.Application.Interfaces;
using BookingManagement.Domain.Entities;
using BookingManagement.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace BookingManagement.Tests.Application;

public class CreateBookingCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IBookingRepository> _bookings = new();
    private readonly Mock<IRepository<AuditLog>> _auditLogs = new();
    private readonly CreateBookingCommandHandler _handler;

    private static readonly DateTime Today = DateTime.UtcNow.Date;

    public CreateBookingCommandHandlerTests()
    {
        _unitOfWork.SetupGet(u => u.Bookings).Returns(_bookings.Object);
        _unitOfWork.SetupGet(u => u.AuditLogs).Returns(_auditLogs.Object);
        _handler = new CreateBookingCommandHandler(_unitOfWork.Object, NullLogger<CreateBookingCommandHandler>.Instance);
    }

    private void SetupOverlap(bool hasOverlap)
        => _bookings
            .Setup(b => b.HasOverlapAsync(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(hasOverlap);

    [Fact]
    public async Task Creates_booking_with_audit_log_inside_transaction()
    {
        SetupOverlap(false);

        var result = await _handler.Handle(
            new CreateBookingCommand("room-101", "Suhaib", Today.AddHours(9), Today.AddHours(10)),
            CancellationToken.None);

        result.ResourceId.Should().Be("room-101");
        result.Status.Should().Be(BookingStatus.Confirmed);
        _unitOfWork.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.LockResourceAsync("room-101", It.IsAny<CancellationToken>()), Times.Once);
        _bookings.Verify(b => b.AddAsync(It.Is<Booking>(x => x.UserId == "Suhaib"), It.IsAny<CancellationToken>()), Times.Once);
        _auditLogs.Verify(a => a.AddAsync(It.Is<AuditLog>(l => l.Action == AuditAction.Created && l.EntityId == result.Id), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Overlap_throws_and_rolls_back()
    {
        SetupOverlap(true);

        var act = () => _handler.Handle(
            new CreateBookingCommand("room-101", "Ahmad", Today.AddHours(9).AddMinutes(30), Today.AddHours(10).AddMinutes(30)),
            CancellationToken.None);

        await act.Should().ThrowAsync<BookingOverlapException>();
        _bookings.Verify(b => b.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
