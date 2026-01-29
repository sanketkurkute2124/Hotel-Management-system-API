using HotelBooking_API.Connection;
using HotelBooking_API.DTOs.AminitiesDTOs;
using HotelBooking_API.DTOs.UserDTOs;
using HotelBooking_API.Extentions;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlTypes;
using System.Reflection.PortableExecutable;

namespace HotelBooking_API.Repository
{
    public class AminityRepository
    {
        private readonly SqlConnectionFactory sqlConnectionFactory;
        public AminityRepository(SqlConnectionFactory _sqlConnectionFactory)
        {
            sqlConnectionFactory = _sqlConnectionFactory;
        }

        public async Task<AddAminityResponseDTO> addaminityresponseasync(AddAminityDTOs addAminityDTOs)
        {
            var con= sqlConnectionFactory.CreateConnection();
            AddAminityResponseDTO addAminityResponseDTO = new AddAminityResponseDTO();
            using var command = new SqlCommand("spAddAmenity",con)
            {
                CommandType=System.Data.CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@Name",addAminityDTOs.Name);
            command.Parameters.AddWithValue("@Description",addAminityDTOs.Description);
            command.Parameters.AddWithValue("@CreatedBy", "System");            
            var aminityID = new SqlParameter("@AmenityID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var status = new SqlParameter("@Status", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var Message= new SqlParameter("@Message", SqlDbType.NVarChar,255) { Direction = ParameterDirection.Output };
            command.Parameters.Add(aminityID);
            command.Parameters.Add(status);
            command.Parameters.Add(Message);
            try
            {
                await con.OpenAsync();
                await command.ExecuteNonQueryAsync();
                if (Convert.ToBoolean(command.Parameters["@Status"].Value))
                {
                    addAminityResponseDTO.Message = Convert.ToString(command.Parameters["@Message"].Value);
                    addAminityResponseDTO.IsCreated = true;
                    addAminityResponseDTO.AminityID = Convert.ToInt32(command.Parameters["@AmenityID"].Value);
                    return addAminityResponseDTO;
                }
                addAminityResponseDTO.Message = Convert.ToString(command.Parameters["@Message"].Value);
                addAminityResponseDTO.IsCreated = false;
                return addAminityResponseDTO;
            }

            catch (SqlException ex)
            {
                addAminityResponseDTO.Message = ex.Message;
                addAminityResponseDTO.IsCreated = false;
                return addAminityResponseDTO;
            }      
        }

        public async Task<UpdateAminityResponseDTO> UpdateAmenityAsync(UpdateAmenityDTO amenity)
        {
            UpdateAminityResponseDTO amenityUpdateResponseDTO = new UpdateAminityResponseDTO()
            {
                AmenityID = amenity.AmenityID
            };

            using var connection = sqlConnectionFactory.CreateConnection();
            using var command = new SqlCommand("spUpdateAmenity", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@AmenityID", amenity.AmenityID);
            command.Parameters.AddWithValue("@Name", amenity.Name);
            command.Parameters.AddWithValue("@Description", amenity.Description);
            command.Parameters.AddWithValue("@IsActive", amenity.IsActive);
            command.Parameters.AddWithValue("@ModifiedBy", "System"); // Assume modified by system or pass a real user
            command.Parameters.Add("@Status", SqlDbType.Bit).Direction = ParameterDirection.Output;
            command.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

            try
            {
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                amenityUpdateResponseDTO.Message = command.Parameters["@Message"].Value.ToString();
                amenityUpdateResponseDTO.IsUpdated = Convert.ToBoolean(command.Parameters["@Status"].Value);
                return amenityUpdateResponseDTO;
            }
            catch (SqlException ex)
            {
                amenityUpdateResponseDTO.Message = ex.Message;
                amenityUpdateResponseDTO.IsUpdated = false;
                return amenityUpdateResponseDTO;
            }
        }

        public async Task<DeleteAminityResponseDTO> DeleteAmenityAsync(int amenity)
        {
            DeleteAminityResponseDTO deleteAminityResponseDTO= new DeleteAminityResponseDTO();
            using var connection = sqlConnectionFactory.CreateConnection();
            using var command = new SqlCommand("spDeleteAmenity", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@AmenityID", amenity);
            command.Parameters.Add("@Status", SqlDbType.Bit).Direction = ParameterDirection.Output;
            command.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
            try
            {
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                deleteAminityResponseDTO.Message = command.Parameters["@Message"].Value.ToString();
                deleteAminityResponseDTO.Status = Convert.ToBoolean(command.Parameters["@Status"].Value);
                return deleteAminityResponseDTO;
            }
            catch (SqlException ex)
            {
                deleteAminityResponseDTO.Message = ex.Message;
                deleteAminityResponseDTO.Status = false;
                return deleteAminityResponseDTO;
            }
        }

        public async Task<AmenityFetchResultDTO> FetchAmenitiesAsync(bool? isActive)
        {
            using var connection = sqlConnectionFactory.CreateConnection();
            using var command = new SqlCommand("spFetchAmenities", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@IsActive", (object)isActive ?? DBNull.Value);
            var statusCode = new SqlParameter("@Status", SqlDbType.Int) { Direction = ParameterDirection.Output };
            var message = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
            command.Parameters.Add(statusCode);
            command.Parameters.Add(message);
            await connection.OpenAsync();
            var amenities = new List<FetchAminityResponseDTO>();
            using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    amenities.Add(new FetchAminityResponseDTO
                    {
                        AmenityID = reader.GetInt32(reader.GetOrdinal("AmenityID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    });
                }
            }
            // Important: Access output parameters after closing the reader, else you will get NULL
            return new AmenityFetchResultDTO
            {
                Amenities = amenities,
                IsSuccess = Convert.ToBoolean(statusCode.Value),
                Message = message.Value.ToString()
            };
        }

        public async Task<FetchAminityResponseDTO> FetchAmenitiesByIdAsync(int amenityId)
        {
                var con = sqlConnectionFactory.CreateConnection();      
                using var command = new SqlCommand("spFetchAmenityByID", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@AmenityID", amenityId);
                await con.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();
                if (!reader.Read())
                {
                    return null;
                }
                var response = new FetchAminityResponseDTO
                {
                    AmenityID = reader.GetInt32(reader.GetOrdinal("AmenityID")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                };
                return response;
        }
    }
}
 