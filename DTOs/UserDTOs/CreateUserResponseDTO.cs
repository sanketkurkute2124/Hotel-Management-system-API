namespace HotelBooking_API.DTOs.UserDTOs
{
    public class CreateUserResponseDTO
    {
        public int UserId {  get; set; }
        public string message {  get; set; }    

        public bool IsCreated {  get; set; }
    }
}
