using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BL_Room_Reservation.Entities;

namespace BL_Room_Reservation.Data.Configuration;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(150);
        builder.Property(r => r.Description).HasMaxLength(1000);
        builder.Property(r => r.RowsCount).IsRequired();
        builder.Property(r => r.ColumnsCount).IsRequired();
        builder.Property(r => r.ImageUrl).HasMaxLength(500);
        builder.Property(r => r.IsActive).IsRequired().HasDefaultValue(true);
    }
}