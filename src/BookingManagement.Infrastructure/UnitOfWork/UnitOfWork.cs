using BookingManagement.Application.Interfaces;
using BookingManagement.Domain.Entities;
using BookingManagement.Infrastructure.Persistence;
using BookingManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BookingManagement.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly BookingManagementDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(BookingManagementDbContext context)
    {
        _context = context;
        Bookings = new BookingRepository(context);
        RecurringSeries = new Repository<RecurringBookingSeries>(context);
        AuditLogs = new Repository<AuditLog>(context);
        Resources = new Repository<Resource>(context);
    }

    public IBookingRepository Bookings { get; }
    public IRepository<RecurringBookingSeries> RecurringSeries { get; }
    public IRepository<AuditLog> AuditLogs { get; }
    public IRepository<Resource> Resources { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
            throw new InvalidOperationException("A transaction is already in progress.");

        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task LockResourceAsync(string resourceId, CancellationToken cancellationToken = default)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"""INSERT INTO "Resources" ("Id") VALUES ({resourceId}) ON CONFLICT ("Id") DO NOTHING""",
            cancellationToken);
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"""SELECT "Id" FROM "Resources" WHERE "Id" = {resourceId} FOR UPDATE""",
            cancellationToken);
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
            return;

        await _context.SaveChangesAsync(cancellationToken);
        await _transaction.CommitAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
            return;

        await _transaction.RollbackAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }
}
