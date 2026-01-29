using Azure;
using HotelBooking_API.DTOs.UserDTOs;
using HotelBooking_API.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Runtime.InteropServices;

namespace HotelBooking_API.Controllers
{
    [ApiController]
    [Route("Controller")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly UserRepository _userRepository;

        public UserController(ILogger<UserController> logger, UserRepository userRepository)
        {
            _logger = logger;
            _userRepository = userRepository;
        }

        [HttpPost("Add")]
        public async Task<APIResponse<CreateUserResponseDTO>> AddUser(CreateUserDTO createUserDTO)
        {
            _logger.LogInformation("sdffe", createUserDTO);
            if (!ModelState.IsValid)
            {
                _logger.LogInformation("Invalid data of request body");
                return new APIResponse<CreateUserResponseDTO>(HttpStatusCode.BadRequest, "invalid data");
            }
            try
            {
                var response = await _userRepository.AddUserAsync(createUserDTO);
                _logger.LogInformation("efsefsdsfsdf:{CreateUserResponseDTO}", response);
                if (response.IsCreated)
                {
                    return new APIResponse<CreateUserResponseDTO>(response, response.message);
                }
                else
                {
                    return new APIResponse<CreateUserResponseDTO>(HttpStatusCode.BadRequest, response.message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new user with email {Email}", createUserDTO.Email);
                return new APIResponse<CreateUserResponseDTO>(HttpStatusCode.InternalServerError, "Registration Failed.", ex.Message);

            }
        }

        [HttpPost("AssigenRole")]
        public async Task<APIResponse<UserRoleResponseDTO>> AssigenRole(UserRoleDTO userRoleDTO)
        {
            _logger.LogInformation("The role can be assigen:{UserRoleREsponseDTO}");
            if (!ModelState.IsValid)
            {
                _logger.LogInformation("Invalid body of the request data");
                return new APIResponse<UserRoleResponseDTO>(HttpStatusCode.BadRequest, "Invalid data in the request body");
            }
            try
            {
                var response = await _userRepository.AssignRoleToUserAsync(userRoleDTO);
                if (response.IsActive)
                {
                    return new APIResponse<UserRoleResponseDTO>(response, response.message);
                }
                else
                {
                    return new APIResponse<UserRoleResponseDTO>(HttpStatusCode.BadRequest, response.message);
                }
            }
            catch
            {
                _logger.LogInformation("Unable to assigen the the User to role", userRoleDTO.RoleID, userRoleDTO.UserID);

                return new APIResponse<UserRoleResponseDTO>(HttpStatusCode.BadRequest, "Invalid data in the request body");
            }
        }


        [HttpGet("AllList")]
        public async Task<APIResponse<List<UserResponseDTO>>> AllList(bool? isActive = null)
        {
            _logger.LogInformation("All List :{UserResponseDTO}");
            try
            {
                var users = await _userRepository.AllListAsync(isActive);
                return new APIResponse<List<UserResponseDTO>>(users, "Retrieved all Users Successfully.");
            }

            catch
            {
                _logger.LogInformation("Unable to retrive list");
                return new APIResponse<List<UserResponseDTO>>(HttpStatusCode.BadRequest, "Server error");
            }
        }

        [HttpGet("GetKByID")]
        public async Task<APIResponse<UserResponseDTO>> GetBytheID(int Uid)
        {
            _logger.LogInformation("U by the id:{Uid}");
            try
            {
                var user = await _userRepository.GetBytheID(Uid);
                if (user != null)
                {
                    return new APIResponse<UserResponseDTO>(user, "Retrieved Users Successfully.");
                }
                else
                {
                    return new APIResponse<UserResponseDTO>(HttpStatusCode.NotFound, "Record not found");
                }
            }
            catch
            {
                _logger.LogInformation("Unable to retrive list");
                return new APIResponse<UserResponseDTO>(HttpStatusCode.BadRequest, "Server error");
            }
        }

        [HttpPost("Login")]
        public async Task<APIResponse<LoginUserResponseDTO>> LoginUser([FromBody] LoginUserDTO loginUserDTO)
        {
            _logger.LogInformation("Request Received for LoginUser {@LoginUserDTO}", loginUserDTO);
            if (!ModelState.IsValid)
            {
                return new APIResponse<LoginUserResponseDTO>(HttpStatusCode.BadRequest, "Invalid Data in the Requrest Body");
            }
            try
            {
                var response = await _userRepository.LoginUserAsync(loginUserDTO);
                if (response.IsLoggedIn)
                {
                    return new APIResponse<LoginUserResponseDTO>(response);
                }
                return new APIResponse<LoginUserResponseDTO>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging in user with email {Email}", loginUserDTO.Email);
                return new APIResponse<LoginUserResponseDTO>(HttpStatusCode.InternalServerError, "Login failed.", ex.Message);
            }
        }

        [HttpDelete("DeleteData/{id}")]
        public async Task<APIResponse<DeleteResponseDTO>> DeleteData(int id)
        {
            _logger.LogInformation("Request for delete data{DeleteResponseData}");
            try
            {
                if (id == null)
                {
                    return new APIResponse<DeleteResponseDTO>(HttpStatusCode.NotFound, "User not found.");
                }
                var response = await _userRepository.DeleteAsync(id);
                if (response.IsDeleted)
                {
                    return new APIResponse<DeleteResponseDTO>(response, response.Message);
                }
                return new APIResponse<DeleteResponseDTO>(HttpStatusCode.BadRequest, response.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserID}", id);
                return new APIResponse<DeleteResponseDTO>(HttpStatusCode.InternalServerError, "Internal server error: " + ex.Message);
            }
        }

        [HttpPut("Update/{id}")]
        public async Task<APIResponse<UpdateDataResponseDTO>> UpdateUser(int id, [FromBody] UpdateDataDTO updateUserDTO)
        {
            _logger.LogInformation("Request Received for UpdateUser {@UpdateUserDTO}", updateUserDTO);
            if (!ModelState.IsValid)
            {
                _logger.LogInformation("UpdateUser Invalid Request Body");
                return new APIResponse<UpdateDataResponseDTO>(HttpStatusCode.BadRequest, "Invalid Request Body");
            }

            if (id != updateUserDTO.UserID)
            {
                _logger.LogInformation("UpdateUser Mismatched User ID.");
                return new APIResponse<UpdateDataResponseDTO>(HttpStatusCode.BadRequest, "Mismatched User ID.");
            }
            try
            {
                var response = await _userRepository.UpdateUserAsync(updateUserDTO);
                if (response.IsUpdated)
                {
                    return new APIResponse<UpdateDataResponseDTO>(response, response.Message);
                }
                return new APIResponse<UpdateDataResponseDTO>(HttpStatusCode.BadRequest, response.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserID}", updateUserDTO.UserID);
                return new APIResponse<UpdateDataResponseDTO>(HttpStatusCode.InternalServerError, "Update Failed.", ex.Message);
            }
        }

        [HttpPost("ToggleInformation")]
        public async Task<IActionResult> ToggleUserActiveAsync(bool isActive, int UserId)
        {

            _logger.LogInformation("Request For the Toggle the user information");
            try
            {
                var response = await _userRepository.ToggleUserActiveAsync(isActive, UserId);
                if (response.sucess)
                {
                    return Ok(new { Message = "User activation status updated successfully." });
                }
                else
                {
                    return BadRequest(new {Message=response.message});
                }
            }
            catch(Exception ex)    
            {
                _logger.LogError(ex, "Error toggle updating user information of user ", UserId);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
    }
}
