using BL_Room_Reservation.Entities;
using BL_Room_Reservation.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace BL_Room_Reservation.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Ensure database is created / migrations applied
            await context.Database.MigrateAsync();

            // Skip seeding if rooms already exist
            if (await context.Rooms.AnyAsync())
            {
                return;
            }

            // Retrieve an existing Manager or Admin user to assign as event creator
            var creator = await context.Users
                .FirstOrDefaultAsync(u => !u.IsDeleted && (u.RoleId == (int)UserRole.Manager || u.RoleId == (int)UserRole.Admin))
                ?? await context.Users.FirstOrDefaultAsync(u => !u.IsDeleted);

            if (creator == null)
            {
                // Cannot seed events without at least one existing user in the database
                return;
            }

            // 1. Seed Rooms
            var cinemaRoom = new Room
            {
                Name = "Salle IMAX Horizon",
                Description = "Grande salle équipée d'un écran incurvé 4K et son Dolby Atmos.",
                Type = RoomType.CinemaHall,
                RowsCount = 6,
                ColumnsCount = 8,
                Capacity = 48,
                ImageUrl = "https://unsplash.com",
                IsActive = true
            };

            var coworkingRoom = new Room
            {
                Name = "Espace Coworking Loft",
                Description = "Postes de travail ergonomiques avec fibre optique dédiée et café inclus.",
                Type = RoomType.CoworkingSpace,
                RowsCount = 3,
                ColumnsCount = 4,
                Capacity = 12,
                ImageUrl = "https://unsplash.com",
                IsActive = true
            };

            context.Rooms.AddRange(cinemaRoom, coworkingRoom);
            await context.SaveChangesAsync();

            // 2. Seed Seats for Cinema Room (6 rows A-F x 8 columns)
            var seats = new List<Seat>();
            for (int row = 0; row < cinemaRoom.RowsCount; row++)
            {
                char rowLetter = (char)('A' + row);
                for (int col = 0; col < cinemaRoom.ColumnsCount; col++)
                {
                    var category = SeatCategory.Standard;
                    decimal surcharge = 0m;

                    // Row A has accessible seats on the edges
                    if (row == 0 && (col == 0 || col == cinemaRoom.ColumnsCount - 1))
                    {
                        category = SeatCategory.AccessiblePRM;
                    }
                    // Rows D & E central seats are VIP
                    else if ((row == 3 || row == 4) && (col >= 2 && col <= 5))
                    {
                        category = SeatCategory.VIP;
                        surcharge = 4.50m;
                    }

                    seats.Add(new Seat
                    {
                        RoomId = cinemaRoom.Id,
                        Label = $"{rowLetter}{col + 1}",
                        RowIndex = row,
                        ColumnIndex = col,
                        Category = category,
                        PriceSurcharge = surcharge,
                        IsActive = true
                    });
                }
            }

            // 3. Seed Seats/Desks for Coworking Room (3 rows x 4 columns)
            for (int row = 0; row < coworkingRoom.RowsCount; row++)
            {
                char rowLetter = (char)('A' + row);
                for (int col = 0; col < coworkingRoom.ColumnsCount; col++)
                {
                    bool isWindowSeat = col == 0 || col == coworkingRoom.ColumnsCount - 1;
                    seats.Add(new Seat
                    {
                        RoomId = coworkingRoom.Id,
                        Label = $"Desk-{rowLetter}{col + 1}",
                        RowIndex = row,
                        ColumnIndex = col,
                        Category = isWindowSeat ? SeatCategory.VIP : SeatCategory.Standard,
                        PriceSurcharge = isWindowSeat ? 3.00m : 0m,
                        IsActive = true
                    });
                }
            }

            context.Seats.AddRange(seats);
            await context.SaveChangesAsync();

            // 4. Seed Events (SEO-friendly catalog items)
            var baseDate = DateTime.UtcNow.Date.AddDays(1);

            var movieEvent = new Event
            {
                Title = "Dune : Troisième Partie (Avant-Première)",
                Slug = "dune-troisieme-partie-avant-premiere",
                Description = "Projection exceptionnelle en format IMAX Laser avec son immersif.",
                Category = "Cinéma",
                DurationMinutes = 165,
                ImageUrl = "https://unsplash.com",
                IsPublished = true,
                CreatedByUserId = creator.Id
            };

            var coworkingEvent = new Event
            {
                Title = "Journée Coworking & Networking Tech",
                Slug = "journee-coworking-networking-tech",
                Description = "Réservez votre poste individuel pour la journée avec accès salle de réunion.",
                Category = "Coworking",
                DurationMinutes = 480,
                ImageUrl = "https://unsplash.com",
                IsPublished = true,
                CreatedByUserId = creator.Id
            };

            context.Events.AddRange(movieEvent, coworkingEvent);
            await context.SaveChangesAsync();

            // 5. Seed EventSessions
            var sessions = new List<EventSession>
            {
                new EventSession
                {
                    EventId = movieEvent.Id,
                    RoomId = cinemaRoom.Id,
                    StartTime = baseDate.AddHours(19).AddMinutes(30),
                    EndTime = baseDate.AddHours(22).AddMinutes(15),
                    BasePrice = 14.00m
                },
                new EventSession
                {
                    EventId = movieEvent.Id,
                    RoomId = cinemaRoom.Id,
                    StartTime = baseDate.AddDays(1).AddHours(20).AddMinutes(30),
                    EndTime = baseDate.AddDays(1).AddHours(23).AddMinutes(15),
                    BasePrice = 14.00m
                },
                new EventSession
                {
                    EventId = coworkingEvent.Id,
                    RoomId = coworkingRoom.Id,
                    StartTime = baseDate.AddHours(9),
                    EndTime = baseDate.AddHours(17),
                    BasePrice = 25.00m
                }
            };

            context.EventSessions.AddRange(sessions);
            await context.SaveChangesAsync();

            // 6. Seed a sample Confirmed Reservation (to test occupied seats on the SVG map)
            var firstSession = sessions[0];
            var occupiedSeats = await context.Seats
                .Where(s => s.RoomId == cinemaRoom.Id && (s.Label == "D4" || s.Label == "D5"))
                .ToListAsync();

            if (occupiedSeats.Count > 0)
            {
                var sampleReservation = new Reservation
                {
                    ReferenceCode = "RES-2026-00001",
                    UserId = creator.Id,
                    EventSessionId = firstSession.Id,
                    Status = ReservationStatus.Confirmed,
                    TotalAmount = occupiedSeats.Sum(s => firstSession.BasePrice + s.PriceSurcharge),
                    CreatedAt = DateTime.UtcNow
                };

                context.Reservations.Add(sampleReservation);
                await context.SaveChangesAsync();

                var reservationItems = occupiedSeats.Select(seat => new ReservationItem
                {
                    ReservationId = sampleReservation.Id,
                    EventSessionId = firstSession.Id,
                    SeatId = seat.Id,
                    UnitPrice = firstSession.BasePrice + seat.PriceSurcharge
                }).ToList();

                context.ReservationItems.AddRange(reservationItems);
                await context.SaveChangesAsync();
            }
        }
    }
}
