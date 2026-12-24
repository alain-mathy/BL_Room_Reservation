using System.Data;

namespace BL_Room_Reservation.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Street { get; set; }
        public string? HouseNumber { get; set; }
        public string? PostalCode { get; set; }
        public string? City { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastLogin { get; set; }
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether the user's email address has been verified.
        /// </summary>
        public bool IsEmailConfirmed { get; set; } = false;

        /// <summary>
        /// Gets or sets the 6-digit verification code sent by email.
        /// </summary>
        public string? VerificationCode { get; set; }

        /// <summary>
        /// Gets or sets the UTC expiration date and time for the verification code.
        /// </summary>
        public DateTime? VerificationCodeExpiresAt { get; set; }

        public int RoleId { get; set; }
        public Role Role { get; set; } = default!;

        public ICollection<Event> CreatedEvents { get; set; } = [];
        public ICollection<Reservation> Reservations { get; set; } = [];

    }
}
