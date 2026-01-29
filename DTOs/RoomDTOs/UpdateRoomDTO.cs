using Microsoft.AspNetCore.Http;
using System.Data;

namespace HotelBooking_API.DTOs.RoomDTOs
{
    public class UpdateRoomDTO
    {
        public int RoomID;
        public string RoomNumber;
        public int RoomTypeID;
        public decimal Price;
        public string BedType;
        public string ViewType;
        public string Status;
        public bool IsActive;
        public string ModifiedBy;
        public int StatusCode;
        public string Message;
    }
}
