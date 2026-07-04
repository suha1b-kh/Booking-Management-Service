using BookingManagement.Application.Interfaces;
using BookingManagement.Application.Queries.GetBookings;
using BookingManagement.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace BookingManagement.Tests.Application;

public class GetBookingsQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IBookingRepository> _bookings = new();
    private readonly GetBookingsQueryHandler _handler;

    private static readonly DateTime Today = DateTime.UtcNow.Date;

    public GetBookingsQueryHandlerTests()
    {
        _unitOfWork.SetupGet(u => u.Bookings).Returns(_bookings.Object);
        _handler = new GetBookingsQueryHandler(_unitOfWork.Object);
    }

    private static Booking NewBooking(string resourceId, string userId, DateTime start, DateTime end, bool cancelled = false)
    {
        var booking = new Booking(resourceId, userId, start, end);
        if (cancelled) booking.Cancel();
        return booking;
    }

    private void SetupBookings(params Booking[] bookings)
        => _bookings.Setup(b => b.Query())
            .Returns(bookings.AsAsyncQueryable());

    [Fact]
    public async Task Excludes_cancelled_by_default_and_filters_by_resource()
    {
        SetupBookings(
            NewBooking("room-101", "Suhaib",   Today.AddHours(9),  Today.AddHours(10)),
            NewBooking("room-101", "Ahmad",    Today.AddHours(11), Today.AddHours(12), cancelled: true),
            NewBooking("room-202", "Abdallah", Today.AddHours(13), Today.AddHours(14).AddMinutes(30)));

        var result = await _handler.Handle(new GetBookingsQuery("room-101"), CancellationToken.None);

        result.Items.Should().ContainSingle();
        result.Items[0].UserId.Should().Be("Suhaib");
    }

    [Fact]
    public async Task Pages_results_ordered_by_start_time()
    {
        var bookings = new[]
        {
            NewBooking("room-101", "Suhaib",   Today.AddHours(9),  Today.AddHours(10)),
            NewBooking("room-101", "Ahmad",    Today.AddHours(11), Today.AddHours(12)),
            NewBooking("room-202", "Abdallah", Today.AddHours(13), Today.AddHours(14).AddMinutes(30)),
            NewBooking("room-102", "Sara",     Today.AddDays(1).AddHours(15), Today.AddDays(1).AddHours(16)),
            NewBooking("room-101", "Suhaib",   Today.AddDays(1).AddHours(9),  Today.AddDays(1).AddHours(10)),
            NewBooking("room-101", "Ahmad",    Today.AddDays(1).AddHours(11), Today.AddDays(1).AddHours(12)),
        };
        SetupBookings(bookings);

        var page1 = await _handler.Handle(new GetBookingsQuery(null, Page: 1, PageSize: 4), CancellationToken.None);
        var page2 = await _handler.Handle(new GetBookingsQuery(null, Page: 2, PageSize: 4), CancellationToken.None);

        page1.Items.Should().HaveCount(4);
        page2.Items.Should().HaveCount(2);
        page1.TotalCount.Should().Be(6);
        page1.TotalPages.Should().Be(2);
        page1.Items[0].UserId.Should().Be("Suhaib");
    }
}
