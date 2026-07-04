using BookingManagement.Application.Interfaces;
using BookingManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingManagement.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly DbSet<T> Set;

    public Repository(BookingManagementDbContext context)
    {
        Set = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await Set.FindAsync([id], cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => await Set.AddAsync(entity, cancellationToken);

    public IQueryable<T> Query() => Set;
}
