namespace HotelBooking_API.DTOs.AminitiesDTOs
{
    public class FetchAminityResponseDTO
    {
        public bool IsActive { get; internal set; }
        public string Description { get; internal set; }
        public string Name { get; internal set; }
        public int AmenityID { get; internal set; }
    }
}
