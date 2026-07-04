using System.Text.Json;
using BookingManagement.Application.DTOs;
using BookingManagement.Application.Exceptions;
using BookingManagement.Application.Interfaces;
using BookingManagement.Domain.Entities;
using BookingManagement.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BookingManagement.Application.Commands.CreateRecurringBooking;

public class CreateRecurringBookingCommandHandler
    : IRequestHandler<CreateRecurringBookingCommand, RecurringBookingResultDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateRecurringBookingCommandHandler> _logger;

    public CreateRecurringBookingCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateRecurringBookingCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<RecurringBookingResultDto> Handle(
        CreateRecurringBookingCommand request, CancellationToken cancellationToken)
    {
        var series = new RecurringBookingSeries(
            request.ResourceId, request.UserId, request.StartTime, request.EndTime,
            request.Frequency, request.Interval, request.SeriesStartDate, request.SeriesEndDate);

        var occurrences = ExpandOccurrences(request);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            await _unitOfWork.LockResourceAsync(request.ResourceId, cancellationToken);

            if (await _unitOfWork.Bookings.HasAnyOverlapAsync(request.ResourceId, occurrences, cancellationToken))
                throw new BookingOverlapException(request.ResourceId);

            await _unitOfWork.RecurringSeries.AddAsync(series, cancellationToken);

            var bookings = new List<Booking>();
            foreach (var (start, end) in occurrences)
            {
                var booking = new Booking(request.ResourceId, request.UserId, start, end, series.Id);
                await _unitOfWork.Bookings.AddAsync(booking, cancellationToken);
                bookings.Add(booking);
            }

            var snapshot = JsonSerializer.Serialize(new
            {
                SeriesId = series.Id,
                request.ResourceId,
                request.UserId,
                Count = bookings.Count
            });
            var audit = new AuditLog(nameof(RecurringBookingSeries), series.Id, AuditAction.Created, request.UserId, snapshot);
            await _unitOfWork.AuditLogs.AddAsync(audit, cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);

            _logger.LogInformation("Recurring series {SeriesId} created for resource {ResourceId} by {UserId} — {Count} bookings",
                series.Id, request.ResourceId, request.UserId, bookings.Count);

            return new RecurringBookingResultDto(
                series.Id, bookings.Count, bookings.Select(BookingDto.FromEntity).ToList());
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static List<(DateTime Start, DateTime End)> ExpandOccurrences(CreateRecurringBookingCommand request)
    {
        var stepDays = request.Frequency == RecurrenceFrequency.Weekly
            ? request.Interval * 7
            : request.Interval;

        var occurrences = new List<(DateTime, DateTime)>();
        for (var date = request.SeriesStartDate; date <= request.SeriesEndDate; date = date.AddDays(stepDays))
        {
            var start = date.ToDateTime(request.StartTime, DateTimeKind.Utc);
            var end = date.ToDateTime(request.EndTime, DateTimeKind.Utc);
            occurrences.Add((start, end));
        }

        return occurrences;
    }
}
