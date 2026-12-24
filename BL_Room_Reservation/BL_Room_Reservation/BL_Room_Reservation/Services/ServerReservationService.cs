using BL_Room_Reservation.Data;
using BL_Room_Reservation.Entities;
using BL_Room_Reservation.Shared.DTOs.Admin;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.ReservationItems;
using BL_Room_Reservation.Shared.DTOs.Reservations;
using BL_Room_Reservation.Shared.Enums;
using BL_Room_Reservation.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BL_Room_Reservation.Services
{
    public class ServerReservationService(
        IDbContextFactory<AppDbContext> dbFactory,
        IHttpContextAccessor httpContextAccessor) : IReservationService
    {
        public async Task<ServiceResponse<ReservationDTO>> CreatePendingReservationAsync(CreateReservationDTO dto)
        {
            int? userId = GetCurrentUserId();
            if (userId is null)
            {
                return ServiceResponse<ReservationDTO>.Fail("You must be logged in to book seats.");
            }

            await using var context = await dbFactory.CreateDbContextAsync();
            var now = DateTime.UtcNow;

            var session = await context.EventSessions
                .Include(s => s.Event)
                .Include(s => s.Room)
                .FirstOrDefaultAsync(s => s.Id == dto.EventSessionId && !s.IsCancelled);

            if (session is null)
            {
                return ServiceResponse<ReservationDTO>.Fail("Session not found or cancelled.");
            }

            if (session.StartTime <= now)
            {
                return ServiceResponse<ReservationDTO>.Fail("Cannot book seats for a session that has already started.");
            }

            // Release any expired pending carts for this session
            var expiredReservations = await context.Reservations
                .Include(r => r.Items)
                .Where(r => r.EventSessionId == dto.EventSessionId &&
                            r.Status == ReservationStatus.Pending &&
                            r.ExpiresAt <= now)
                .ToListAsync();

            if (expiredReservations.Count > 0)
            {
                foreach (var exp in expiredReservations)
                {
                    exp.Status = ReservationStatus.Expired;
                    context.ReservationItems.RemoveRange(exp.Items);
                }
                await context.SaveChangesAsync();
            }

            var distinctSeatIds = dto.SeatIds.Distinct().ToList();
            var seats = await context.Seats
                .Where(s => s.RoomId == session.RoomId && s.IsActive && distinctSeatIds.Contains(s.Id))
                .ToListAsync();

            if (seats.Count != distinctSeatIds.Count)
            {
                return ServiceResponse<ReservationDTO>.Fail("One or more selected seats are invalid.");
            }

            // Check if any seat is already booked
            bool alreadyTaken = await context.ReservationItems
                .AnyAsync(ri => ri.EventSessionId == dto.EventSessionId && distinctSeatIds.Contains(ri.SeatId));

            if (alreadyTaken)
            {
                return ServiceResponse<ReservationDTO>.Fail("One or more selected seats were just taken by another user.");
            }

            var reservation = new Reservation
            {
                ReferenceCode = $"RES-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                UserId = userId.Value,
                EventSessionId = session.Id,
                Status = ReservationStatus.Pending,
                CreatedAt = now,
                ExpiresAt = now.AddMinutes(10), // 10-minute cart lock
                TotalAmount = seats.Sum(s => session.BasePrice + s.PriceSurcharge)
            };

            context.Reservations.Add(reservation);

            try
            {
                await context.SaveChangesAsync();

                var items = seats.Select(seat => new ReservationItem
                {
                    ReservationId = reservation.Id,
                    EventSessionId = session.Id,
                    SeatId = seat.Id,
                    UnitPrice = session.BasePrice + seat.PriceSurcharge
                }).ToList();

                context.ReservationItems.AddRange(items);
                await context.SaveChangesAsync();

                return ServiceResponse<ReservationDTO>.Ok(
                    MapToDTO(reservation, session.Event.Title, session.Room.Name, session.StartTime, seats),
                    "Seats reserved for 10 minutes.");
            }
            catch (DbUpdateException)
            {
                // Triggered if two users hit the unique index (EventSessionId, SeatId) simultaneously
                return ServiceResponse<ReservationDTO>.Fail("One of the selected seats was just reserved by someone else.");
            }
        }

        public async Task<ServiceResponse<ReservationDTO>> ConfirmReservationAsync(int reservationId)
        {
            int? userId = GetCurrentUserId();
            if (userId is null)
            {
                return ServiceResponse<ReservationDTO>.Fail("Unauthorized.");
            }

            await using var context = await dbFactory.CreateDbContextAsync();
            var now = DateTime.UtcNow;

            var reservation = await context.Reservations
                .Include(r => r.EventSession).ThenInclude(es => es.Event)
                .Include(r => r.EventSession).ThenInclude(es => es.Room)
                .Include(r => r.Items).ThenInclude(i => i.Seat)
                .FirstOrDefaultAsync(r => r.Id == reservationId && r.UserId == userId.Value);

            if (reservation is null)
            {
                return ServiceResponse<ReservationDTO>.Fail("Reservation not found.");
            }

            if (reservation.Status == ReservationStatus.Confirmed)
            {
                return ServiceResponse<ReservationDTO>.Ok(MapToDTO(reservation), "Reservation already confirmed.");
            }

            if (reservation.Status != ReservationStatus.Pending || reservation.ExpiresAt <= now)
            {
                reservation.Status = ReservationStatus.Expired;
                context.ReservationItems.RemoveRange(reservation.Items);
                await context.SaveChangesAsync();
                return ServiceResponse<ReservationDTO>.Fail("Your cart has expired. Please select your seats again.");
            }

            reservation.Status = ReservationStatus.Confirmed;
            reservation.ExpiresAt = null;
            await context.SaveChangesAsync();

            return ServiceResponse<ReservationDTO>.Ok(MapToDTO(reservation), "Booking confirmed!");
        }

        public async Task<ServiceResponse<bool>> CancelReservationAsync(int reservationId)
        {
            int? userId = GetCurrentUserId();
            if (userId is null)
            {
                return ServiceResponse<bool>.Fail("Unauthorized.");
            }

            await using var context = await dbFactory.CreateDbContextAsync();

            bool isAdminOrManager = httpContextAccessor.HttpContext?.User.IsInRole(nameof(UserRole.Admin)) == true ||
                                    httpContextAccessor.HttpContext?.User.IsInRole(nameof(UserRole.Manager)) == true;

            var reservation = await context.Reservations
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == reservationId && (r.UserId == userId.Value || isAdminOrManager));

            if (reservation is null)
            {
                return ServiceResponse<bool>.Fail("Reservation not found.");
            }

            reservation.Status = ReservationStatus.Cancelled;
            reservation.ExpiresAt = null;
            // Free up the seats in the database
            context.ReservationItems.RemoveRange(reservation.Items);

            await context.SaveChangesAsync();
            return ServiceResponse<bool>.Ok(true, "Reservation cancelled and seats released.");
        }

        public async Task<ServiceResponse<List<ReservationDTO>>> GetMyReservationsAsync()
        {
            int? userId = GetCurrentUserId();
            if (userId is null)
            {
                return ServiceResponse<List<ReservationDTO>>.Fail("Unauthorized.");
            }

            await using var context = await dbFactory.CreateDbContextAsync();

            var reservations = await context.Reservations
                .AsNoTracking()
                .Include(r => r.EventSession).ThenInclude(es => es.Event)
                .Include(r => r.EventSession).ThenInclude(es => es.Room)
                .Include(r => r.Items).ThenInclude(i => i.Seat)
                .Where(r => r.UserId == userId.Value)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var dtos = reservations.Select(MapToDTO).ToList();
            return ServiceResponse<List<ReservationDTO>>.Ok(dtos);
        }

        public async Task<ServiceResponse<List<ReservationDTO>>> GetSessionReservationsAsync(int sessionId)
        {
            await using var context = await dbFactory.CreateDbContextAsync();

            var reservations = await context.Reservations
                .AsNoTracking()
                .Include(r => r.EventSession).ThenInclude(es => es.Event)
                .Include(r => r.EventSession).ThenInclude(es => es.Room)
                .Include(r => r.Items).ThenInclude(i => i.Seat)
                .Where(r => r.EventSessionId == sessionId && r.Status == ReservationStatus.Confirmed)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var dtos = reservations.Select(MapToDTO).ToList();
            return ServiceResponse<List<ReservationDTO>>.Ok(dtos);
        }

        private int? GetCurrentUserId()
        {
            var claim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out int userId) ? userId : null;
        }

        private static ReservationDTO MapToDTO(Reservation r) => new()
        {
            Id = r.Id,
            ReferenceCode = r.ReferenceCode,
            EventSessionId = r.EventSessionId,
            EventTitle = r.EventSession.Event.Title,
            RoomName = r.EventSession.Room.Name,
            SessionStartTime = r.EventSession.StartTime,
            Status = r.Status,
            TotalAmount = r.TotalAmount,
            CreatedAt = r.CreatedAt,
            ExpiresAt = r.ExpiresAt,
            Items = r.Items.Select(i => new ReservationItemDTO
            {
                SeatId = i.SeatId,
                SeatLabel = i.Seat.Label,
                Category = i.Seat.Category,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        private static ReservationDTO MapToDTO(Reservation r, string eventTitle, string roomName, DateTime startTime, List<Seat> seats) => new()
        {
            Id = r.Id,
            ReferenceCode = r.ReferenceCode,
            EventSessionId = r.EventSessionId,
            EventTitle = eventTitle,
            RoomName = roomName,
            SessionStartTime = startTime,
            Status = r.Status,
            TotalAmount = r.TotalAmount,
            CreatedAt = r.CreatedAt,
            ExpiresAt = r.ExpiresAt,
            Items = seats.Select(s => new ReservationItemDTO
            {
                SeatId = s.Id,
                SeatLabel = s.Label,
                Category = s.Category,
                UnitPrice = r.EventSession?.BasePrice + s.PriceSurcharge ?? 0m
            }).ToList()
        };

        public async Task<ServiceResponse<DashboardStatsDTO>> GetDashboardStatsAsync()
        {
            await using var context = await dbFactory.CreateDbContextAsync();
            var now = DateTime.UtcNow;

            var confirmedReservations = await context.Reservations
                .AsNoTracking()
                .Include(r => r.EventSession).ThenInclude(es => es.Event)
                .Include(r => r.EventSession).ThenInclude(es => es.Room)
                .Include(r => r.Items).ThenInclude(i => i.Seat)
                .Where(r => r.Status == ReservationStatus.Confirmed)
                .ToListAsync();

            var upcomingSessions = await context.EventSessions
                .AsNoTracking()
                .Where(s => !s.IsCancelled && s.StartTime >= now)
                .OrderBy(s => s.StartTime)
                .Take(8)
                .Select(s => new SessionOccupancyDTO
                {
                    SessionId = s.Id,
                    EventTitle = s.Event.Title,
                    RoomName = s.Room.Name,
                    StartTime = s.StartTime,
                    TotalSeats = s.Room.Seats.Count(seat => seat.IsActive),
                    SoldSeats = s.ReservationItems.Count(ri => ri.Reservation.Status == ReservationStatus.Confirmed),
                    Revenue = s.ReservationItems
                        .Where(ri => ri.Reservation.Status == ReservationStatus.Confirmed)
                        .Sum(ri => (decimal?)ri.UnitPrice) ?? 0m
                })
                .ToListAsync();

            var stats = new DashboardStatsDTO
            {
                TotalRevenue = confirmedReservations.Sum(r => r.TotalAmount),
                ConfirmedBookingsCount = confirmedReservations.Count,
                TotalTicketsSold = confirmedReservations.Sum(r => r.Items.Count),
                AverageOccupancyRate = upcomingSessions.Count > 0
                    ? Math.Round(upcomingSessions.Average(s => s.OccupancyRate), 1)
                    : 0,
                UpcomingSessions = upcomingSessions,
                RecentBookings = confirmedReservations
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(6)
                    .Select(MapToDTO)
                    .ToList()
            };

            return ServiceResponse<DashboardStatsDTO>.Ok(stats);
        }

    }
}

