namespace HotelBooking_API.DTOs.AminitiesDTOs
{
    public class UpdateAmenityDTO
    {

        public int AmenityID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string ModifiedBy { get; set; }
    }
}
