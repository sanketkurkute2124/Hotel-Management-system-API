namespace HotelBooking_API.DTOs.RoomDTOs
{
    public class CreateRoomDTO
    {        
        public string RoomNumber { get; set; }

        public int RoomTypeID { get; set; }
        public decimal Price { get; set; }
        public string  BedType { get; set; }

        public string ViewType { get; set; }

        public string Status { get; set; }

        public bool IsActive { get; set; }

        public string CreatedBy { get; set; }

        public int NewRoomID { get; set; }

        public int StatusCode { get; set; }

        public string Message { get; set; } 

    }
}
