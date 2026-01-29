using HotelBooking_API.Connection;
using HotelBooking_API.DTOs.UserDTOs;
using HotelBooking_API.Extentions;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HotelBooking_API.Repository
{
    public class UserRepository
    {    
        private readonly SqlConnectionFactory _connectionFactory;
        public UserRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<CreateUserResponseDTO> AddUserAsync(CreateUserDTO createUserDTO)
        {
            using var con = _connectionFactory.CreateConnection();
            CreateUserResponseDTO createUserResponseDTO = new CreateUserResponseDTO();
            using var command = new SqlCommand("spAddUser", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@Email", createUserDTO.Email);
            command.Parameters.AddWithValue("@PasswordHash", createUserDTO.Password);
            command.Parameters.AddWithValue("@CreatedBy", "System");
            var userIdParam = new SqlParameter("@UserID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(userIdParam);
            command.Parameters.Add(errorMessageParam);
            var UserId = (int)userIdParam.Value;
            if (UserId != -1)
            {
               createUserResponseDTO.UserId = UserId;
               createUserResponseDTO.IsCreated= true;
               createUserResponseDTO.message = "User created Sucessfully";
            }
            var message = errorMessageParam.Value?.ToString();
            createUserResponseDTO.IsCreated = false;
            createUserResponseDTO.message = message ?? "An unknown error occurred while creating the user.";
            return createUserResponseDTO;
        }
      
        public async Task<UserRoleResponseDTO> AssignRoleToUserAsync(UserRoleDTO userRole)
        {
            using var con=_connectionFactory.CreateConnection();
            UserRoleResponseDTO userRoleResponseDTO = new UserRoleResponseDTO();
            using var command = new SqlCommand("spAssignUserRole", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@UserID", userRole.UserID);
            command.Parameters.AddWithValue("@RoleID", userRole.RoleID);
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errorMessageParam);
            await con.OpenAsync();
            command.ExecuteNonQuery();

            var message = errorMessageParam.Value?.ToString();
            if(!string.IsNullOrEmpty(message))
            {
                userRoleResponseDTO.message = "Not assigen the user role";
                userRoleResponseDTO.IsActive = false;
            }
            else
            {
                userRoleResponseDTO.message = "assigen the user role";
                userRoleResponseDTO.IsActive = true;
            }
            return userRoleResponseDTO;
        }

        public async Task<List<UserResponseDTO>> AllListAsync(bool? isActive)
        {
            var con = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spListAllUsers", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@IsActive", (object)isActive ?? DBNull.Value);
            await con.OpenAsync();
            using var result = await command.ExecuteReaderAsync();
            List<UserResponseDTO> values = new System.Collections.Generic.List<UserResponseDTO>();

            while (result.Read())
            {
                values.Add(new UserResponseDTO
                {
                    UserID = result.GetInt32("UserID"),
                    Email = result.GetString("Email"),
                    IsActive = result.GetBoolean("IsActive"),
                    RoleID = result.GetInt32("RoleID"),
                    LastLogin = result.GetValueByColumn<DateTime?>("LastLogin")
                });
            }
            return values;
        }

        public async Task<UserResponseDTO> GetBytheID(int UserID)
        {
            var con= _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spGetUserByID",con)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@UserID", UserID);
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errorMessageParam);
            await con.OpenAsync();
            using var result = await command.ExecuteReaderAsync();
            if (!result.Read())
            {
                return null;
            }
            var response=new UserResponseDTO
            {
                UserID = result.GetInt32("UserID"),
                Email = result.GetString("Email"),
                IsActive = result.GetBoolean("IsActive"),
                RoleID = result.GetInt32("RoleID"),
                LastLogin = result.GetValueByColumn<DateTime?>("LastLogin")
            };
            return response;
        }

        public async Task<LoginUserResponseDTO> LoginUserAsync(LoginUserDTO loginUserDTO)
        {
            var con=_connectionFactory.CreateConnection();
            using var command = new SqlCommand("spLoginUser", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@Email",loginUserDTO.Email);
            command.Parameters.AddWithValue("@PasswordHash", loginUserDTO.PasswordHash);
            var errormessageParam = new SqlParameter("ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output,
            };
            var UserIdParam = new SqlParameter("UserID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output,
            };
            command.Parameters.Add(errormessageParam);
            command.Parameters.Add(UserIdParam);
            await con.OpenAsync();
            command.ExecuteNonQuery();
            var success = UserIdParam.Value != DBNull.Value && (int)UserIdParam.Value > 0;
            LoginUserResponseDTO response = new LoginUserResponseDTO( );
            if (success)               
            {               
                var userId = Convert.ToInt32(UserIdParam.Value);
                response.UserID = userId;
                response.ErrorMessage = "Logging in sucessfully";
                response.IsLoggedIn = true;
                return response;
            }
            var message=errormessageParam.Value.ToString();
            response.ErrorMessage = message;
            response.IsLoggedIn = false;
            return response;
        }

        public async Task<DeleteResponseDTO> DeleteAsync(int id)
        {
            var con=_connectionFactory.CreateConnection();
            using var command = new SqlCommand("spToggleUserActive", con)
            {
                CommandType = CommandType.StoredProcedure,
            };
            command.Parameters.AddWithValue("@UserID",id);
            command.Parameters.AddWithValue("@IsActive", false);
            var errormessageParam = new SqlParameter("ErrorMessage", SqlDbType.NChar, 50)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errormessageParam);        
            await con.OpenAsync();
            command.ExecuteNonQuery();
            var  message= errormessageParam.Value.ToString();
            DeleteResponseDTO deleteResponseDTO = new DeleteResponseDTO();
            if(!string.IsNullOrEmpty(message))
            {
                deleteResponseDTO.Message = message;
                deleteResponseDTO.IsDeleted = false;
            }
            else
            {
                deleteResponseDTO.Message = message;
                deleteResponseDTO.IsDeleted = true;
            }
            return deleteResponseDTO;
        }

        public async Task<UpdateDataResponseDTO> UpdateUserAsync(UpdateDataDTO user)
        {
            UpdateDataResponseDTO updateUserResponseDTO = new UpdateDataResponseDTO()
            {
                UserId = user.UserID
            };
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spUpdateUserInformation", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@UserID", user.UserID);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@Password", user.Password);
            command.Parameters.AddWithValue("@ModifiedBy", "System");
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errorMessageParam);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            var message = errorMessageParam.Value?.ToString();
            if (string.IsNullOrEmpty(message))
            {
                updateUserResponseDTO.Message = "User Information Updated.";
                updateUserResponseDTO.IsUpdated = true;
            }
            else
            {
                updateUserResponseDTO.Message = message;
                updateUserResponseDTO.IsUpdated = false;
            }
            return updateUserResponseDTO;
        }


        public async Task<(bool sucess,string message)>ToggleUserActiveAsync(bool isActive,int UserId)
        {
            var con=_connectionFactory.CreateConnection();
            using var command = new SqlCommand("spToggleUserActive",con)
            {
               CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@UserID", UserId);
            command.Parameters.AddWithValue("@IsActive", isActive);              
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errorMessageParam);
            await con.OpenAsync();
            await command.ExecuteNonQueryAsync();
            var message = errorMessageParam.Value?.ToString();
            var Sucess=string.IsNullOrEmpty(message);
            return (Sucess,message);
        }
    }
}
 