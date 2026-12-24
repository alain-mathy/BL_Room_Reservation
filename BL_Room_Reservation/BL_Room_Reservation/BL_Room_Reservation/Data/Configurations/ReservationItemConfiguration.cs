using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BL_Room_Reservation.Entities;

namespace BL_Room_Reservation.Data.Configuration;

public class ReservationItemConfiguration : IEntityTypeConfiguration<ReservationItem>
{
    public void Configure(EntityTypeBuilder<ReservationItem> builder)
    {
        builder.ToTable("ReservationItems");
        builder.HasKey(ri => ri.Id);
        builder.Property(ri => ri.UnitPrice).HasPrecision(10, 2);

        // Prevents double-booking the same seat for the same session
        builder.HasIndex(ri => new { ri.EventSessionId, ri.SeatId }).IsUnique();

        builder.HasOne(ri => ri.Reservation)
            .WithMany(r => r.Items)
            .HasForeignKey(ri => ri.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ri => ri.EventSession)
            .WithMany(es => es.ReservationItems)
            .HasForeignKey(ri => ri.EventSessionId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ri => ri.Seat)
            .WithMany(s => s.ReservationItems)
            .HasForeignKey(ri => ri.SeatId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}