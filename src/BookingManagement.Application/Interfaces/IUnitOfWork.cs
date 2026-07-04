namespace BookingManagement.Application.Interfaces;

public interface IUnitOfWork
{
    IBookingRepository Bookings { get; }
    IRepository<Domain.Entities.RecurringBookingSeries> RecurringSeries { get; }
    IRepository<Domain.Entities.AuditLog> AuditLogs { get; }
    IRepository<Domain.Entities.Resource> Resources { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task LockResourceAsync(string resourceId, CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
