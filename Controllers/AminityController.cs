using Azure;
using HotelBooking_API.Connection;
using HotelBooking_API.DTOs.AminitiesDTOs;
using HotelBooking_API.DTOs.UserDTOs;
using HotelBooking_API.Repository;
using Microsoft.AspNetCore.Mvc;
using Serilog.Core;
using System.Net;

namespace HotelBooking_API.Controllers
{
    [ApiController]
    [Route("Controller")]
    public class AminityController : ControllerBase
    {
        private readonly AminityRepository _aminityRepository;
        private readonly ILogger _logger;

        public AminityController(AminityRepository aminityRepository, ILogger<AminityController> logger)
        {
            _aminityRepository = aminityRepository;
            _logger = logger;
        }

        [HttpPost("addAminity")]
        public async Task<APIResponse<AddAminityResponseDTO>> AddAminityAsync(AddAminityDTOs addAminityDTOs)
        {
            _logger.LogInformation("Get the request for add the aminity");

            //try
            //{
            var response = await _aminityRepository.addaminityresponseasync(addAminityDTOs);
            if (response.IsCreated)
            {
                return new APIResponse<AddAminityResponseDTO>(response);
            }
            return new APIResponse<AddAminityResponseDTO>(response);
            //}
            //catch (Exception ex)
            //{
            //    return new APIResponse<AddAminityResponseDTO>(HttpStatusCode.NotFound,);
            //}
        }


        [HttpPut("Update")]
        public async Task<APIResponse<UpdateAminityResponseDTO>> UpdateAmenity(int id, [FromBody] UpdateAmenityDTO amenity)
        {
            try
            {
                if (id != amenity.AmenityID)
                {
                    _logger.LogInformation("UpdateRoom Mismatched Amenity ID");
                    return new APIResponse<UpdateAminityResponseDTO>(HttpStatusCode.BadRequest, "Mismatched Amenity ID.");
                }
                if (!ModelState.IsValid)
                {
                    return new APIResponse<UpdateAminityResponseDTO>(HttpStatusCode.BadRequest, "Invalid Request Body");
                }
                var response = await _aminityRepository.UpdateAmenityAsync(amenity);
                if (response.IsUpdated)
                {
                    return new APIResponse<UpdateAminityResponseDTO>(response, response.Message);
                }
                return new APIResponse<UpdateAminityResponseDTO>(HttpStatusCode.BadRequest, response.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating amenity.");
                return new APIResponse<UpdateAminityResponseDTO>(HttpStatusCode.InternalServerError, "An error occurred while processing your request.", ex.Message);
            }
        }


        [HttpDelete("DeleteAminity")]
        public async Task<APIResponse<DeleteAminityResponseDTO>> DeleteData(int id)
        {
            _logger.LogInformation("Request for delete data{DeleteResponseData}");
            try
            {
                var response = await _aminityRepository.DeleteAmenityAsync(id);
                if (response.Status)
                {
                    return new APIResponse<DeleteAminityResponseDTO>(response, response.Message);
                }
                return new APIResponse<DeleteAminityResponseDTO>(HttpStatusCode.BadRequest, response.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserID}", id);
                return new APIResponse<DeleteAminityResponseDTO>(HttpStatusCode.InternalServerError, "Internal server error: " + ex.Message);
            }
        }


        [HttpGet("fetchAminity")]
        public async Task<APIResponse<AmenityFetchResultDTO>> AllList(bool? isActive = null)
        {
            _logger.LogInformation("All List :{UserResponseDTO}");
            try
            {
                var response = await _aminityRepository.FetchAmenitiesAsync(isActive);
                if (response.IsSuccess)
                {
                    return new APIResponse<AmenityFetchResultDTO>(response, "Retrieved all Users Successfully.");
                }
                else
                {
                    return new APIResponse<AmenityFetchResultDTO>(HttpStatusCode.BadRequest, "Undable toretrive the user list suceesfully");
                }
            }
            catch
            {
                _logger.LogInformation("Unable to retrive list");
                return new APIResponse<AmenityFetchResultDTO>(HttpStatusCode.BadRequest, "Server error");
            }
        }


        [HttpGet("fetchAminityById")]
        public async Task<APIResponse<FetchAminityResponseDTO>> FetchAminityById(int amenities)
        {
            _logger.LogInformation("Fetching amenity details for AmenityID: {AmenityId}", amenities); 
            try
            {
                var response = await _aminityRepository.FetchAmenitiesByIdAsync(amenities);
                if (response != null)
                {
                    return new APIResponse<FetchAminityResponseDTO>(response, "Amenity retrieved successfully.");
                }
                else
                {                    
                    return new APIResponse<FetchAminityResponseDTO>(HttpStatusCode.NotFound, "Unable to retrieve amenity details.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error fetching amenity details for AmenityID: {AmenityId}. Exception: {ExceptionMessage}", amenities, ex.Message);
                return new APIResponse<FetchAminityResponseDTO>(HttpStatusCode.InternalServerError, "Server error while retrieving amenity.");
            }
        }

    }
}