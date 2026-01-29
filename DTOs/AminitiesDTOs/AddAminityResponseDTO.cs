using System.Runtime.Intrinsics.X86;

namespace HotelBooking_API.DTOs.AminitiesDTOs
{
    public class AddAminityResponseDTO
    {
        public int AminityID {  get; set; }
        public bool IsCreated { get; set; }
        public string Message { get; set; }
    }
}
