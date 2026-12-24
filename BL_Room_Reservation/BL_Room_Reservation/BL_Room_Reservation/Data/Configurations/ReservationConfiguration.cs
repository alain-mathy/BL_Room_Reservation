using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BL_Room_Reservation.Entities;

namespace BL_Room_Reservation.Data.Configuration;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.ReferenceCode).IsRequired().HasMaxLength(50);
        builder.Property(r => r.TotalAmount).HasPrecision(10, 2);
        builder.Property(r => r.Status).IsRequired().HasMaxLength(20);
        builder.Property(r => r.TotalAmount).HasPrecision(10, 2);
        builder.Property(r => r.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(r => r.ExpiresAt).IsRequired(false);

        builder.HasIndex(r => r.ReferenceCode).IsUnique();

        builder.HasOne(r => r.User)
            .WithMany(u => u.Reservations)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.EventSession)
            .WithMany(es => es.Reservations)
            .HasForeignKey(r => r.EventSessionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}