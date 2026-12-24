using BL_Room_Reservation.Data;
using BL_Room_Reservation.Entities;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Events;
using BL_Room_Reservation.Shared.DTOs.EventSessions;
using BL_Room_Reservation.Shared.DTOs.Seats;
using BL_Room_Reservation.Shared.Enums;
using BL_Room_Reservation.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace BL_Room_Reservation.Services
{
    public class ServerEventService(
        IDbContextFactory<AppDbContext> dbFactory,
        IHttpContextAccessor httpContextAccessor) : IEventService
    {
        public async Task<ServiceResponse<List<EventSummaryDTO>>> GetPublishedEventsAsync(string? category = null, string? search = null)
        {
            
            await using var context = await dbFactory.CreateDbContextAsync();
            var now = DateTime.UtcNow;

            var query = context.Events
                .AsNoTracking()
                .Where(e => e.IsPublished);

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(e => e.Category.ToLower() == category.Trim().ToLower());
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                query = query.Where(e => e.Title.ToLower().Contains(term) || e.Description.ToLower().Contains(term));
            }

            var events = await query
                .OrderByDescending(e => e.CreatedAt)
                .Select(e => new EventSummaryDTO
                {
                    Id = e.Id,
                    Title = e.Title,
                    Slug = e.Slug,
                    Description = e.Description,
                    Category = e.Category,
                    DurationMinutes = e.DurationMinutes,
                    ImageUrl = e.ImageUrl,
                    Currency = e.Currency,
                    IsPublished = e.IsPublished,
                    StartingPrice = e.Sessions
                        .Where(s => !s.IsCancelled && s.StartTime >= now)
                        .Select(s => (decimal?)s.BasePrice)
                        .Min(),
                    NextSessionDate = e.Sessions
                        .Where(s => !s.IsCancelled && s.StartTime >= now)
                        .Select(s => (DateTime?)s.StartTime)
                        .Min(),
                    UpcomingSessionsCount = e.Sessions
                        .Count(s => !s.IsCancelled && s.StartTime >= now)
                })
                .ToListAsync();

            return ServiceResponse<List<EventSummaryDTO>>.Ok(events);
        }

        public async Task<ServiceResponse<EventDetailDTO>> GetEventBySlugAsync(string slug)
        {
            await using var context = await dbFactory.CreateDbContextAsync();
            var now = DateTime.UtcNow;

            var ev = await context.Events
                .AsNoTracking()
                .Where(e => e.Slug == slug && e.IsPublished)
                .Select(e => new EventDetailDTO
                {
                    Id = e.Id,
                    Title = e.Title,
                    Slug = e.Slug,
                    Description = e.Description,
                    Category = e.Category,
                    DurationMinutes = e.DurationMinutes,
                    ImageUrl = e.ImageUrl,
                    IsPublished = e.IsPublished,
                    Sessions = e.Sessions
                        .Where(s => !s.IsCancelled && s.StartTime >= now)
                        .OrderBy(s => s.StartTime)
                        .Select(s => new EventSessionDto
                        {
                            Id = s.Id,
                            EventId = s.EventId,
                            RoomId = s.RoomId,
                            RoomName = s.Room.Name,
                            StartTime = s.StartTime,
                            EndTime = s.EndTime,
                            BasePrice = s.BasePrice,
                            TotalSeats = s.Room.Seats.Count(seat => seat.IsActive),
                            AvailableSeats = s.Room.Seats.Count(seat => seat.IsActive) -
                                s.ReservationItems.Count(ri =>
                                    ri.Reservation.Status == ReservationStatus.Confirmed ||
                                    (ri.Reservation.Status == ReservationStatus.Pending && ri.Reservation.ExpiresAt > now)),
                            IsCancelled = s.IsCancelled
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            return ev is null
                ? ServiceResponse<EventDetailDTO>.Fail("Event not found.")
                : ServiceResponse<EventDetailDTO>.Ok(ev);
        }

        public async Task<ServiceResponse<SessionSeatMapDTO>> GetSessionSeatMapAsync(int sessionId)
        {
            await using var context = await dbFactory.CreateDbContextAsync();
            var now = DateTime.UtcNow;

            // Clean up expired pending reservations for this session before rendering the SVG map
            await ReleaseExpiredReservationsAsync(context, sessionId, now);

            var session = await context.EventSessions
                .AsNoTracking()
                .Include(s => s.Event)
                .Include(s => s.Room)
                    .ThenInclude(r => r.Seats)
                .FirstOrDefaultAsync(s => s.Id == sessionId && !s.IsCancelled);

            if (session is null)
            {
                return ServiceResponse<SessionSeatMapDTO>.Fail("Session not found or cancelled.");
            }

            var occupiedSeatIds = await context.ReservationItems
                .AsNoTracking()
                .Where(ri => ri.EventSessionId == sessionId &&
                    (ri.Reservation.Status == ReservationStatus.Confirmed ||
                    (ri.Reservation.Status == ReservationStatus.Pending && ri.Reservation.ExpiresAt > now)))
                .Select(ri => ri.SeatId)
                .ToHashSetAsync();

            var seatMap = new SessionSeatMapDTO
            {
                SessionId = session.Id,
                EventTitle = session.Event.Title,
                EventSlug = session.Event.Slug,
                StartTime = session.StartTime,
                EndTime = session.EndTime,
                BasePrice = session.BasePrice,
                RoomName = session.Room.Name,
                RoomType = session.Room.Type,
                RowsCount = session.Room.RowsCount,
                ColumnsCount = session.Room.ColumnsCount,
                Currency = session.Currency,
                Seats = session.Room.Seats
                    .OrderBy(s => s.RowIndex)
                    .ThenBy(s => s.ColumnIndex)
                    .Select(s => new SeatDTO
                    {
                        Id = s.Id,
                        Label = s.Label,
                        RowIndex = s.RowIndex,
                        ColumnIndex = s.ColumnIndex,
                        Category = s.Category,
                        Price = session.BasePrice + s.PriceSurcharge,
                        IsOccupied = !s.IsActive || occupiedSeatIds.Contains(s.Id),
                        IsActive = s.IsActive
                    })
                    .ToList()
            };

            return ServiceResponse<SessionSeatMapDTO>.Ok(seatMap);
        }

        public async Task<ServiceResponse<List<EventSummaryDTO>>> GetAllEventsForManagementAsync()
        {
            await using var context = await dbFactory.CreateDbContextAsync();
            var now = DateTime.UtcNow;

            var events = await context.Events
                .AsNoTracking()
                .OrderByDescending(e => e.CreatedAt)
                .Select(e => new EventSummaryDTO
                {
                    Id = e.Id,
                    Title = e.Title,
                    Slug = e.Slug,
                    Description = e.Description,
                    Category = e.Category,
                    DurationMinutes = e.DurationMinutes,
                    ImageUrl = e.ImageUrl,
                    IsPublished = e.IsPublished,
                    StartingPrice = e.Sessions.Select(s => (decimal?)s.BasePrice).Min(),
                    NextSessionDate = e.Sessions.Where(s => s.StartTime >= now).Select(s => (DateTime?)s.StartTime).Min(),
                    UpcomingSessionsCount = e.Sessions.Count(s => !s.IsCancelled && s.StartTime >= now),
                    Currency = e.Currency
                })
                .ToListAsync();

            return ServiceResponse<List<EventSummaryDTO>>.Ok(events);
        }

        public async Task<ServiceResponse<EventDetailDTO>> CreateEventAsync(CreateEventDTO dto)
        {
            int? userId = GetCurrentUserId();
            if (userId is null)
            {
                return ServiceResponse<EventDetailDTO>.Fail("Unauthorized user.");
            }

            await using var context = await dbFactory.CreateDbContextAsync();

            string baseSlug = GenerateSlug(dto.Title);
            string slug = baseSlug;
            int counter = 1;

            while (await context.Events.AnyAsync(e => e.Slug == slug))
            {
                slug = $"{baseSlug}-{counter++}";
            }

            var ev = new Event
            {
                Title = dto.Title.Trim(),
                Slug = slug,
                Description = dto.Description.Trim(),
                Category = dto.Category.Trim(),
                DurationMinutes = dto.DurationMinutes,
                ImageUrl = dto.ImageUrl?.Trim(),
                IsPublished = dto.IsPublished,
                CreatedByUserId = userId.Value,
                CreatedAt = DateTime.UtcNow
            };

            context.Events.Add(ev);
            await context.SaveChangesAsync();

            var detail = new EventDetailDTO
            {
                Id = ev.Id,
                Title = ev.Title,
                Slug = ev.Slug,
                Description = ev.Description,
                Category = ev.Category,
                DurationMinutes = ev.DurationMinutes,
                ImageUrl = ev.ImageUrl,
                IsPublished = ev.IsPublished,
                Sessions = []
            };
            return ServiceResponse<EventDetailDTO>.Ok(detail, "Event created successfully.");
        }
        public async Task<ServiceResponse<EventSessionDto>> CreateSessionAsync(CreateEventSessionDTO dto)
        {
            await using var context = await dbFactory.CreateDbContextAsync();
            var ev = await context.Events.FindAsync(dto.EventId);
            if (ev is null)
            {
                return ServiceResponse<EventSessionDto>.Fail("Event not found.");
            }
            var room = await context.Rooms.Include(r => r.Seats).FirstOrDefaultAsync(r => r.Id == dto.RoomId);
            if (room is null || !room.IsActive)
            {
                return ServiceResponse<EventSessionDto>.Fail("Room not found or inactive.");
            }
            DateTime startUtc = dto.StartTime.ToUniversalTime();
            DateTime endUtc = startUtc.AddMinutes(ev.DurationMinutes);
            // Prevent overlapping sessions in the same room (with a 15-minute buffer)
            bool hasConflict = await context.EventSessions.AnyAsync(s =>
            s.RoomId == dto.RoomId &&
            !s.IsCancelled &&
            startUtc < s.EndTime.AddMinutes(15) &&
            endUtc.AddMinutes(15) > s.StartTime);
            if (hasConflict)
            {
                return ServiceResponse<EventSessionDto>.Fail("The room is already booked during this time slot (including 15-min buffer).");
            }
            var session = new EventSession
            {
                EventId = ev.Id,
                RoomId = room.Id,
                StartTime = startUtc,
                EndTime = endUtc,
                BasePrice = dto.BasePrice,
                IsCancelled = false,
                Currency = ev.Currency
            };
            context.EventSessions.Add(session);
            await context.SaveChangesAsync();
            int activeSeatsCount = room.Seats.Count(s => s.IsActive);
            var sessionDto = new EventSessionDto
            {
                Id = session.Id,
                EventId = session.EventId,
                RoomId = session.RoomId,
                RoomName = room.Name,
                StartTime = session.StartTime,
                EndTime = session.EndTime,
                BasePrice = session.BasePrice,
                TotalSeats = activeSeatsCount,
                AvailableSeats = activeSeatsCount,
                IsCancelled = false,
                Currency = session.Currency
            };
            return ServiceResponse<EventSessionDto>.Ok(sessionDto, "Session scheduled successfully.");
        }
        public async Task<ServiceResponse<bool>> CancelSessionAsync(int sessionId)
        {
            await using var context = await dbFactory.CreateDbContextAsync();
            var session = await context.EventSessions.FindAsync(sessionId);
            if (session is null)
            {
                return ServiceResponse<bool>.Fail("Session not found.");
            }
            session.IsCancelled = true;
            await context.SaveChangesAsync();
            return ServiceResponse<bool>.Ok(true, "Session cancelled.");
        }
        private static async Task ReleaseExpiredReservationsAsync(AppDbContext context, int sessionId, DateTime now)
        {
            var expired = await context.Reservations
            .Include(r => r.Items)
            .Where(r => r.EventSessionId == sessionId &&
            r.Status == ReservationStatus.Pending &&
            r.ExpiresAt <= now)
            .ToListAsync();
            if (expired.Count > 0)
            {
                foreach (var res in expired)
                {
                    res.Status = ReservationStatus.Expired;
                    context.ReservationItems.RemoveRange(res.Items);
                }
                await context.SaveChangesAsync();
            }
        }
        private int? GetCurrentUserId()
        {
            var claim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out int userId) ? userId : null;
        }
        private static string GenerateSlug(string title)
        {
            string slug = title.ToLowerInvariant().Trim();
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = Regex.Replace(slug, @"\s+", "-");
            slug = Regex.Replace(slug, @"-+", "-");
            return slug.Trim('-');
        }
    }
}
