using BL_Room_Reservation.Entities;
using BL_Room_Reservation.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Room_Reservation.Data.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(r => r.Name)
                .IsUnique();

            builder.Property(r => r.Description)
                .HasMaxLength(250);

            // Initial seed for Roles
            builder.HasData(
                new Role
                {
                    Id = (int)UserRole.Admin,
                    Name = nameof(UserRole.Admin),
                    Description = "Full system access, user management, and configuration."
                },
                new Role
                {
                    Id = (int)UserRole.Manager,
                    Name = nameof(UserRole.Manager),
                    Description = ""
                },
                new Role
                {
                    Id = (int)UserRole.User,
                    Name = nameof(UserRole.User),
                    Description = "Standard employee"
                }
            );
        }
    }
}
