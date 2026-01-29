using System.ComponentModel.DataAnnotations;

namespace HotelBooking_API.DTOs.RoomTypeDTOs
{
    public class UpdateRoomTypeDTO
    {
        [Required]
        public int RoomTypeId { get; set; }
        public string TypeName { get; set; }

        public string AccessibilityFeatures { get; set; }

        public string Description { get; set; }

       


    }
}
