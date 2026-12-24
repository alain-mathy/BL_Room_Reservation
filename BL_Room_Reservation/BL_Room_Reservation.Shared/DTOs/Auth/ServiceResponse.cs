using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Room_Reservation.Shared.DTOs.Auth
{
    public class ServiceResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ServiceResponse<T> Ok(T data, string message = "Operation successful.")
            => new() { Success = true, Data = data, Message = message };

        public static ServiceResponse<T> Fail(string message)
            => new() { Success = false, Message = message };
    }
}
