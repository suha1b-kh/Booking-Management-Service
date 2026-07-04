using BookingManagement.Application.Commands.CancelBooking;
using BookingManagement.Application.Commands.CreateBooking;
using BookingManagement.Application.Commands.CreateRecurringBooking;
using BookingManagement.Application.DTOs;
using BookingManagement.Application.Queries.GetBookingById;
using BookingManagement.Application.Queries.GetBookings;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookingManagement.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BookingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<BookingDto>>> Get(
        [FromQuery] GetBookingsQuery query, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(query, cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookingDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var booking = await _mediator.Send(new GetBookingByIdQuery(id), cancellationToken);
        return Ok(booking);
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create(CreateBookingCommand command, CancellationToken cancellationToken)
    {
        var booking = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new CancelBookingCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("recurring")]
    public async Task<ActionResult<RecurringBookingResultDto>> CreateRecurring(
        CreateRecurringBookingCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Get), null, result);
    }
}
