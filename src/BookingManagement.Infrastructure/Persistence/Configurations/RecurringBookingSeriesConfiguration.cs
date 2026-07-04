using BookingManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingManagement.Infrastructure.Persistence.Configurations;

public class RecurringBookingSeriesConfiguration : IEntityTypeConfiguration<RecurringBookingSeries>
{
    public void Configure(EntityTypeBuilder<RecurringBookingSeries> builder)
    {
        builder.ToTable("RecurringSeries");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.ResourceId).IsRequired().HasMaxLength(200);
        builder.Property(s => s.UserId).IsRequired().HasMaxLength(200);
        builder.Property(s => s.StartTime).IsRequired();
        builder.Property(s => s.EndTime).IsRequired();
        builder.Property(s => s.SeriesStartDate).IsRequired();
        builder.Property(s => s.SeriesEndDate).IsRequired();
        builder.Property(s => s.Frequency).HasConversion<string>().HasMaxLength(20);
        builder.Property(s => s.Interval);

        builder.HasOne<Resource>()
               .WithMany()
               .HasForeignKey(s => s.ResourceId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
