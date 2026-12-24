using BL_Room_Reservation.Shared.DTOs.Reservations;
using BL_Room_Reservation.Shared.DTOs.Seats;

namespace BL_Room_Reservation.Client.Services
{
    public class CartStateService
    {
        private readonly List<SeatDTO> _selectedSeats = [];

        public int? CurrentSessionId { get; private set; }
        public string EventTitle { get; private set; } = string.Empty;
        public string RoomName { get; private set; } = string.Empty;
        public DateTime? SessionStartTime { get; private set; }
        public string Currency { get; private set; } = "EUR";

        // Active pending reservation locked on the server (10-minute timer)
        public ReservationDTO? ActivePendingReservation { get; private set; }

        public IReadOnlyList<SeatDTO> SelectedSeats => _selectedSeats.AsReadOnly();
        public decimal TotalAmount => _selectedSeats.Sum(s => s.Price);
        public int Count => _selectedSeats.Count;

        public event Action? OnChange;

        public void InitializeSession(SessionSeatMapDTO seatMap)
        {
            if (CurrentSessionId != seatMap.SessionId)
            {
                _selectedSeats.Clear();
                ActivePendingReservation = null;
                CurrentSessionId = seatMap.SessionId;
                EventTitle = seatMap.EventTitle;
                RoomName = seatMap.RoomName;
                SessionStartTime = seatMap.StartTime;
                Currency = seatMap.Currency;
                NotifyStateChanged();
            }
        }


        public bool IsSeatSelected(int seatId) => _selectedSeats.Any(s => s.Id == seatId);

        public void ToggleSeat(SeatDTO seat)
        {
            if (seat.IsOccupied || !seat.IsActive)
                return;

            // If a pending lock existed, reset it when modifying seat selection
            ActivePendingReservation = null;

            var existing = _selectedSeats.FirstOrDefault(s => s.Id == seat.Id);
            if (existing is not null)
            {
                _selectedSeats.Remove(existing);
            }
            else
            {
                _selectedSeats.Add(seat);
            }

            NotifyStateChanged();
        }

        public void RemoveSeat(int seatId)
        {
            var existing = _selectedSeats.FirstOrDefault(s => s.Id == seatId);
            if (existing is not null)
            {
                ActivePendingReservation = null;
                _selectedSeats.Remove(existing);
                NotifyStateChanged();
            }
        }

        public void SetPendingReservation(ReservationDTO reservation)
        {
            ActivePendingReservation = reservation;
            NotifyStateChanged();
        }

        public void Clear()
        {
            _selectedSeats.Clear();
            ActivePendingReservation = null;
            CurrentSessionId = null;
            EventTitle = string.Empty;
            RoomName = string.Empty;
            SessionStartTime = null;
            Currency = "EUR";
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
