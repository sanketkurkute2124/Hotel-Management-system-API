using Azure.Core;
using HotelBooking_API.DTOs.RoomDTOs;
using HotelBooking_API.DTOs.RoomTypeDTOs;
using HotelBooking_API.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace HotelBooking_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomTypeController : ControllerBase
    {
        private readonly RoomTypeRepository roomTypeRepository;
        private readonly ILogger<RoomTypeController> logger;

        public RoomTypeController(RoomTypeRepository roomTypeRepository, ILogger<RoomTypeController> logger)
        {
            this.roomTypeRepository = roomTypeRepository;
            this.logger = logger;
        }

        [HttpGet("GetAllTypes")]
        public async Task<APIResponse<List<RoomTypeDTO>>> RetriveAllRoomTypeAsync([FromQuery] bool? isActive)
        {
            logger.LogInformation("Retrieving all room types. IsActive: {IsActive}", isActive);

            try
            {
                var roomTypes = await roomTypeRepository.RetriveAllRoomTypeAsync(isActive);
                return new APIResponse<List<RoomTypeDTO>>(roomTypes, "Retrieved all room types successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unable to retrieve room type list");
                return new APIResponse<List<RoomTypeDTO>>(HttpStatusCode.InternalServerError, "Server error", ex.Message);
            }
        }
        [HttpGet("GetRoomType/{RoomTypeID}")]
        public async Task<APIResponse<RoomTypeDTO>> GetRoomTypeById(int RoomTypeID)
        {
            logger.LogInformation($"Request Received for GetRoomTypeById, RoomTypeID: {RoomTypeID}");
            try
            {
                var roomType = await roomTypeRepository.RetriveRoomTypeById(RoomTypeID);
                if (roomType == null)
                {
                    return new APIResponse<RoomTypeDTO>(HttpStatusCode.NotFound, "RoomTypeID not found.");
                }
                return new APIResponse<RoomTypeDTO>(roomType, "RoomType fetched successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting Room Type by ID {RoomTypeID}", RoomTypeID);
                return new APIResponse<RoomTypeDTO>(HttpStatusCode.BadRequest, "Error fetching Room Type .", ex.Message);
            }
        }

        [HttpDelete("DeleteRoomTypeById/{RoomTypeId}")]
        public async Task<APIResponse<DeleteRoomTypeResponseDTO>> DeleteRoomTypeById(int RoomTypeId)
        {
            logger.LogInformation("Deleting The Room type by id :{RoomTypeId}");
            try
            {
                var RoomTypeIdFound = await roomTypeRepository.RetriveRoomTypeById(RoomTypeId);
                if (RoomTypeId == null)
                {
                    return new APIResponse<DeleteRoomTypeResponseDTO>(HttpStatusCode.NotFound, "RoomTypeID not found.");
                }
                var DeletedRoomId = await roomTypeRepository.DeleteRoomTypeAsync(RoomTypeId);
                if (DeletedRoomId.IsDeleted)
                {
                    return new APIResponse<DeleteRoomTypeResponseDTO>(DeletedRoomId, "RoomType Deleted successfully.");
                }
                return new APIResponse<DeleteRoomTypeResponseDTO>(HttpStatusCode.BadRequest, DeletedRoomId.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unable to delete the Room Type", RoomTypeId);
                return new APIResponse<DeleteRoomTypeResponseDTO>(HttpStatusCode.BadRequest, "Error fetching Room Type .", ex.Message);
            }
        }

        [HttpPut("UpdateRoomType/{RoomTypeId}")]
        public async Task<APIResponse<UpdateRoomTypeResponseDTO>> UpdateRoomTypeAsyc(int RoomTypeId,[FromBody]UpdateRoomTypeDTO updateRoomTypeDTO)
        {

            logger.LogInformation("Update the Room type by the id:{RoomTypeId}");

            if(!ModelState.IsValid)
            {
                logger.LogInformation("Invalid Request for the update the code");
                return new APIResponse<UpdateRoomTypeResponseDTO>(HttpStatusCode.BadRequest,"Invalid message body");
            }
            if (RoomTypeId !=updateRoomTypeDTO.RoomTypeId)
            {
                logger.LogInformation("Invalid Request for the update the code");
                return new APIResponse<UpdateRoomTypeResponseDTO>(HttpStatusCode.BadRequest, "Invalid RoomType id to update");
            }
            try
            {
                var response = await roomTypeRepository.UpdateRoomTypeAsync(updateRoomTypeDTO);
                if (response.IsUpdated)
                {
                    return new APIResponse<UpdateRoomTypeResponseDTO>(response, response.Message);
                }
                return new APIResponse<UpdateRoomTypeResponseDTO>(HttpStatusCode.BadRequest, response.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error Updating Room Type {RoomTypeId}", RoomTypeId);
                return new APIResponse<UpdateRoomTypeResponseDTO>(HttpStatusCode.InternalServerError, "Update Room Type Failed.", ex.Message);
            }
        }


        [HttpPost("AddRoomType")]
        public async Task<APIResponse<CreateRoomTypeResponseDTO>> createRoomAsync(CreateRoomTypeDTO createRoomTypeDTO)
        {
            logger.LogInformation("Get the request for add the aminity");
            var response = await roomTypeRepository.CreateRoomTypeAsync(createRoomTypeDTO);
            if (response.RoomTypeId != -1)
            {
                return new APIResponse<CreateRoomTypeResponseDTO>(response);
            }
            return new APIResponse<CreateRoomTypeResponseDTO>(response);
        }
    }
}