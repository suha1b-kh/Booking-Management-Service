using BookingManagement.Domain.Entities;

namespace BookingManagement.Infrastructure.Persistence.Seed;

public static class ResourceSeeder
{
    private static readonly string[] ResourceIds = ["room-101", "room-102", "room-202"];

    public static async Task SeedAsync(BookingManagementDbContext context)
    {
        var existing = context.Set<Resource>().Select(r => r.Id).ToHashSet();
        foreach (var id in ResourceIds.Where(id => !existing.Contains(id)))
            context.Set<Resource>().Add(new Resource(id));

        await context.SaveChangesAsync();
    }
}
