namespace HotelBooking_API.DTOs.UserDTOs
{
    public class LoginUserResponseDTO
    {
        public int UserID {  get; set; } 
        public string ErrorMessage { get; set; }

        public bool IsLoggedIn { get; set; }
    }
}
