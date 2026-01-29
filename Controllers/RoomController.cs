using Azure.Core;
using HotelBooking_API.Connection;
using HotelBooking_API.DTOs;
using HotelBooking_API.DTOs.AminitiesDTOs;
using HotelBooking_API.DTOs.RoomDTOs;
using HotelBooking_API.DTOs.UserDTOs;
using HotelBooking_API.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HotelBooking_API.Controllers
{
    [ApiController]
    [Route("Controller")]
    public class RoomController
    {
        private readonly RoomRepository roomRepository;
        private readonly ILogger logger;

        public RoomController(RoomRepository roomRepository, ILogger<RoomController> logger)
        {
            this.roomRepository = roomRepository;
            this.logger = logger;
        }


        [HttpPost("AddRoom")]
        public async Task<APIResponse<CreateRoomResponseDTO>> createRoomAsync(CreateRoomDTO createRoomDTO)
        {
            logger.LogInformation("Get the request for add the aminity");
            var response = await roomRepository.createRoomAsync(createRoomDTO);
            if (response.NewRoomID != -1)
            {
                return new APIResponse<CreateRoomResponseDTO>(response);
            }
            return new APIResponse<CreateRoomResponseDTO>(response);
        }

        [HttpDelete("Delete")]        
        public async Task<APIResponse<DeleteRoomResponseDTO>> deleteRoomAsync(int aminity)
        {
            logger.LogInformation("Get the request for the delete room");
            var response = await roomRepository.DeleteRoomAsync(aminity);
            if (response.RoomID != -1)
            { 
                return new APIResponse<DeleteRoomResponseDTO>(response,"Deleted"); 
            }
            return new APIResponse<DeleteRoomResponseDTO>(HttpStatusCode.BadRequest, "Deleted");
        }


        //[HttpPut("Update")]
        //public async Task<APIResponse<UpdateRoomResponseDTO>> UpdateRoAsync([FromBody] UpdateRoomDTO updateRoomDTO)
        //{
        //    logger.LogInformation("Request Received for UpdateRoom {@UpdateRoomRequestDTO}", updateRoomDTO);
        //    try
        //    {
        //        var response = await roomRepository.updateRoomAsync(updateRoomDTO);
        //        if (response.IsUpdated)
        //        {
        //            return new APIResponse<UpdateRoomResponseDTO>(response, response.Message);
        //        }
        //        return new APIResponse<UpdateRoomResponseDTO>(response, response.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        return new APIResponse<UpdateRoomResponseDTO>(HttpStatusCode.InternalServerError, "Update Room Failed.", ex.Message);
        //    }
        //}
    }
}
