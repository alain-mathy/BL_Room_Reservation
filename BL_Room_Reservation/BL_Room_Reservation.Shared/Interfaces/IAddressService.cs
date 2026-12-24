using BL_Room_Reservation.Shared.DTOs.Address;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.Interfaces
{
    public interface IAddressService
    {
        Task<List<ProxyAddressItem>> SearchAddressesAsync(string query, CancellationToken token = default);
    }
}
