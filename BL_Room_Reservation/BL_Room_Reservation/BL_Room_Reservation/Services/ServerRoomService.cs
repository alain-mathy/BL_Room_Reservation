using BL_Room_Reservation.Data;
using BL_Room_Reservation.Entities;
using BL_Room_Reservation.Shared.DTOs.Auth;
using BL_Room_Reservation.Shared.DTOs.Rooms;
using BL_Room_Reservation.Shared.Enums;
using BL_Room_Reservation.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Room_Reservation.Services
{
    public class ServerRoomService(IDbContextFactory<AppDbContext> dbFactory) : IRoomService
    {
        public async Task<ServiceResponse<List<RoomDTO>>> GetAllRoomsAsync()
        {
            await using var context = await dbFactory.CreateDbContextAsync();

            var rooms = await context.Rooms
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .Select(r => new RoomDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    Type = r.Type,
                    Capacity = r.Capacity,
                    RowsCount = r.RowsCount,
                    ColumnsCount = r.ColumnsCount,
                    ImageUrl = r.ImageUrl,
                    IsActive = r.IsActive
                })
                .ToListAsync();

            return ServiceResponse<List<RoomDTO>>.Ok(rooms);
        }

        public async Task<ServiceResponse<RoomDTO>> GetRoomByIdAsync(int id)
        {
            await using var context = await dbFactory.CreateDbContextAsync();

            var room = await context.Rooms
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new RoomDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    Type = r.Type,
                    Capacity = r.Capacity,
                    RowsCount = r.RowsCount,
                    ColumnsCount = r.ColumnsCount,
                    ImageUrl = r.ImageUrl,
                    IsActive = r.IsActive
                })
                .FirstOrDefaultAsync();

            return room is null
                ? ServiceResponse<RoomDTO>.Fail("Room not found.")
                : ServiceResponse<RoomDTO>.Ok(room);
        }

        public async Task<ServiceResponse<RoomDTO>> CreateRoomAsync(CreateRoomDTO dto)
        {
            await using var context = await dbFactory.CreateDbContextAsync();

            var room = new Room
            {
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim(),
                Type = dto.Type,
                RowsCount = dto.RowsCount,
                ColumnsCount = dto.ColumnsCount,
                Capacity = dto.RowsCount * dto.ColumnsCount,
                ImageUrl = dto.ImageUrl?.Trim(),
                IsActive = true
            };

            context.Rooms.Add(room);
            await context.SaveChangesAsync();

            // Automatically generate the grid of seats for the SVG layout
            var seats = new List<Seat>();
            string prefix = dto.Type == RoomType.CoworkingSpace ? "Desk-" : "";

            for (int row = 0; row < room.RowsCount; row++)
            {
                string rowLabel = GetRowLabel(row);
                for (int col = 0; col < room.ColumnsCount; col++)
                {
                    seats.Add(new Seat
                    {
                        RoomId = room.Id,
                        Label = $"{prefix}{rowLabel}{col + 1}",
                        RowIndex = row,
                        ColumnIndex = col,
                        Category = SeatCategory.Standard,
                        PriceSurcharge = 0m,
                        IsActive = true
                    });
                }
            }

            context.Seats.AddRange(seats);
            await context.SaveChangesAsync();

            var result = new RoomDTO
            {
                Id = room.Id,
                Name = room.Name,
                Description = room.Description,
                Type = room.Type,
                Capacity = room.Capacity,
                RowsCount = room.RowsCount,
                ColumnsCount = room.ColumnsCount,
                ImageUrl = room.ImageUrl,
                IsActive = room.IsActive
            };

            return ServiceResponse<RoomDTO>.Ok(result, "Room and seat layout created successfully.");
        }

        public async Task<ServiceResponse<bool>> ToggleRoomStatusAsync(int id)
        {
            await using var context = await dbFactory.CreateDbContextAsync();

            var room = await context.Rooms.FindAsync(id);
            if (room is null)
            {
                return ServiceResponse<bool>.Fail("Room not found.");
            }

            room.IsActive = !room.IsActive;
            await context.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(room.IsActive, "Room status updated.");
        }

        private static string GetRowLabel(int rowIndex)
        {
            // Supports A-Z, then AA, AB... if rows > 26
            if (rowIndex < 26)
                return ((char)('A' + rowIndex)).ToString();

            return $"{(char)('A' + (rowIndex / 26) - 1)}{(char)('A' + (rowIndex % 26))}";
        }
    }
}
