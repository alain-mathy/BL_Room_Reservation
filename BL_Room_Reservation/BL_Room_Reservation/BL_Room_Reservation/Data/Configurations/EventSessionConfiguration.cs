using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BL_Room_Reservation.Entities;

namespace BL_Room_Reservation.Data.Configuration;

public class EventSessionConfiguration : IEntityTypeConfiguration<EventSession>
{
    public void Configure(EntityTypeBuilder<EventSession> builder)
    {
        builder.ToTable("EventSessions");
        builder.HasKey(es => es.Id);
        builder.Property(es => es.StartTime).IsRequired();
        builder.Property(es => es.EndTime).IsRequired();
        builder.Property(es => es.BasePrice).HasPrecision(10, 2);
        builder.Property(es => es.IsCancelled).IsRequired().HasDefaultValue(false);
        builder.Property(es => es.Currency).IsRequired().HasMaxLength(5).HasDefaultValue("EUR");

        builder.HasOne(es => es.Event)
            .WithMany(e => e.Sessions)
            .HasForeignKey(es => es.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(es => es.Room)
            .WithMany(r => r.Sessions)
            .HasForeignKey(es => es.RoomId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}