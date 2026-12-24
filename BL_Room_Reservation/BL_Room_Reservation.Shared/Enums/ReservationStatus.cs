using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.Enums
{
    public enum ReservationStatus
    {
        Pending = 1,      // In cart / awaiting payment or validation
        Confirmed = 2,    // Paid and booked
        Cancelled = 3,    // Cancelled by user or manager
        Expired = 4       // Cart timeout expired
    }
}
