using BookingManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingManagement.Infrastructure.Persistence.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.ResourceId).IsRequired().HasMaxLength(200);
        builder.Property(b => b.UserId).IsRequired().HasMaxLength(200);
        builder.Property(b => b.StartDateTime).IsRequired();
        builder.Property(b => b.EndDateTime).IsRequired();
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(b => new { b.ResourceId, b.StartDateTime, b.EndDateTime });

        builder.HasOne<Resource>()
               .WithMany()
               .HasForeignKey(b => b.ResourceId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<RecurringBookingSeries>()
               .WithMany()
               .HasForeignKey(b => b.RecurringSeriesId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
