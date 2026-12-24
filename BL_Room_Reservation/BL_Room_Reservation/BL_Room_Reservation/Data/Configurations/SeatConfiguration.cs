using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BL_Room_Reservation.Entities;

namespace BL_Room_Reservation.Data.Configuration;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.ToTable("Seats");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Label).IsRequired().HasMaxLength(20);
        builder.Property(s => s.RowIndex).IsRequired();
        builder.Property(s => s.ColumnIndex).IsRequired();
        builder.Property(s => s.PriceSurcharge).HasPrecision(10, 2);
        builder.Property(s => s.IsActive).IsRequired().HasDefaultValue(true);

        builder.HasIndex(s => new { s.RoomId, s.RowIndex, s.ColumnIndex }).IsUnique();

        builder.HasOne(s => s.Room)
            .WithMany(r => r.Seats)
            .HasForeignKey(s => s.RoomId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}