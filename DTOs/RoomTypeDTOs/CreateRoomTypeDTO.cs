using System.ComponentModel.DataAnnotations;

namespace HotelBooking_API.DTOs.RoomTypeDTOs
{
    public class CreateRoomTypeDTO
    {

        [Required]
        public int RoomTypeId { get; set; }
        public string TypeName { get; set; }

        public string AccessibilityFeatures { get; set; }

        public string Description { get; set; }
        public string CreatedBy { get; set; }

        public int StatusCode { get; set; }

        public string Message { get; set; }
    }
}
