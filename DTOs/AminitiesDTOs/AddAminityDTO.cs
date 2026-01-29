using System.ComponentModel.DataAnnotations;

namespace HotelBooking_API.DTOs.AminitiesDTOs
{
    public class AddAminityDTOs
    {
        [Required(ErrorMessage ="Name field is required")]
        public string Name {  get; set; }

        [Required(ErrorMessage = "Description field is required")]
        public string Description { get; set; }
    }
}
