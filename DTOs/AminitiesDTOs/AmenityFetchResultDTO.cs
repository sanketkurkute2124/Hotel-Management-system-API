namespace HotelBooking_API.DTOs.AminitiesDTOs
{
    public class AmenityFetchResultDTO
    {
        public IEnumerable<FetchAminityResponseDTO> Amenities { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
    }
}
