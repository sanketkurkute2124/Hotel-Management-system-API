using System.ComponentModel.DataAnnotations;

namespace HotelBooking_API.DTOs.UserDTOs
{
    public class LoginUserDTO
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }


        [Required(ErrorMessage = "Password is required")]
        public string PasswordHash { get; set; }

        public int UserID { get; set; }

    }
}
