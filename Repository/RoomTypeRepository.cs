using HotelBooking_API.Connection;
using HotelBooking_API.DTOs.RoomDTOs;
using HotelBooking_API.DTOs.RoomTypeDTOs;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace HotelBooking_API.Repository
{
    public class RoomTypeRepository
    {
        private readonly SqlConnectionFactory sqlConnectionFactory;

        public RoomTypeRepository(SqlConnectionFactory sqlConnectionFactory)
        {
            this.sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<List<RoomTypeDTO>> RetriveAllRoomTypeAsync(bool? isActive)
        {
            using var conn = sqlConnectionFactory.CreateConnection();
            using var command = new SqlCommand("spGetAllRoomTypes", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (isActive.HasValue)
            {
                command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive.Value });
            }

            await conn.OpenAsync();

            var roomTypes = new List<RoomTypeDTO>();
            using var reader = await command.ExecuteReaderAsync();

            // Helper to find first matching column name from a list of candidates
            static int FindOrdinal(DbDataReader r, params string[] candidates)
            {
                foreach (var name in candidates)
                {
                    try
                    {
                        var ord = r.GetOrdinal(name);
                        return ord;
                    }
                    catch (IndexOutOfRangeException)
                    {
                        // try next candidate
                    }
                }
                return -1;
            }

            // Determine ordinals once
            int ordRoomTypeId = FindOrdinal(reader, "RoomTypeID", "Id", "ID");
            int ordName = FindOrdinal(reader, "Name", "TypeName", "RoomTypeName", "Type");
            int ordAccessibility = FindOrdinal(reader, "AccessibilityFeatures", "Accessibility", "Features");
            int ordDescription = FindOrdinal(reader, "Description", "Desc");
            int ordIsActive = FindOrdinal(reader, "IsActive", "Active", "Is_Active");

            while (await reader.ReadAsync())
            {
                var dto = new RoomTypeDTO
                {
                    RoomTypeID = ordRoomTypeId >= 0 && !reader.IsDBNull(ordRoomTypeId) ? reader.GetInt32(ordRoomTypeId) : 0,
                    TypeName = ordName >= 0 && !reader.IsDBNull(ordName) ? reader.GetString(ordName) : string.Empty,
                    AccessibilityFeatures = ordAccessibility >= 0 && !reader.IsDBNull(ordAccessibility) ? reader.GetString(ordAccessibility) : string.Empty,
                    Description = ordDescription >= 0 && !reader.IsDBNull(ordDescription) ? reader.GetString(ordDescription) : string.Empty,
                    IsActive = ordIsActive >= 0 && !reader.IsDBNull(ordIsActive) && reader.GetBoolean(ordIsActive)
                };

                roomTypes.Add(dto);
            }

            return roomTypes;
        }
        public async Task<RoomTypeDTO> RetriveRoomTypeById(int RoomTypeID)
        {
            using var conn = sqlConnectionFactory.CreateConnection();
            using var command = new SqlCommand("spGetRoomTypeById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();

            command.Parameters.AddWithValue("@RoomTypeID",RoomTypeID);
            using var reader = await command.ExecuteReaderAsync();

            if(!reader.Read())
            {
                return null;
            }

            var RoomType = new RoomTypeDTO
            {
                RoomTypeID = RoomTypeID,
                TypeName = reader.GetString("TypeName"),
                AccessibilityFeatures = reader.GetString("AccessibilityFeatures"),
                Description = reader.GetString("Description"),
                IsActive = reader.GetBoolean("IsActive")
            };
            return RoomType;

        }
        public async Task<DeleteRoomTypeResponseDTO> DeleteRoomTypeAsync(int RoomTypeId)
        {
            DeleteRoomTypeResponseDTO deleteRoomTypeResponseDTO=new DeleteRoomTypeResponseDTO();
            using var conn = sqlConnectionFactory.CreateConnection();
            using var command = new SqlCommand("spToggleRoomTypeActive", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RoomTypeId", RoomTypeId));
            command.Parameters.AddWithValue("@IsActive", false);
            var statusCode = new SqlParameter("@StatusCode", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            var message = new SqlParameter("@Message", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };

            command.Parameters.Add(statusCode);
            command.Parameters.Add(message);
            try
            {
                await conn.OpenAsync();
                await command.ExecuteNonQueryAsync();
                deleteRoomTypeResponseDTO.Message= "Room Type Deleted Successfully";
                deleteRoomTypeResponseDTO.IsDeleted = (int)statusCode.Value == 0;
                return deleteRoomTypeResponseDTO;

            }
            catch (Exception ex)
            {
                deleteRoomTypeResponseDTO.Message = "Room Type Deleted Successfully";
                deleteRoomTypeResponseDTO.IsDeleted = (int)statusCode.Value == 0;
                return deleteRoomTypeResponseDTO;
            }
         
        }

        public async Task<UpdateRoomTypeResponseDTO> UpdateRoomTypeAsync(UpdateRoomTypeDTO updateRoomTypeDTO)
        {
            UpdateRoomTypeResponseDTO updateRoomTypeResponseDTO = new UpdateRoomTypeResponseDTO()
            {
                RoomTypeId = updateRoomTypeDTO.RoomTypeId
            };
            using var conn =  sqlConnectionFactory.CreateConnection();

            using var command = new SqlCommand("spUpdateRoomType", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@RoomTypeID", updateRoomTypeDTO.RoomTypeId));
            command.Parameters.Add(new SqlParameter("@TypeName", updateRoomTypeDTO.TypeName));
            command.Parameters.Add(new SqlParameter("@AccessibilityFeatures", updateRoomTypeDTO.AccessibilityFeatures));
            
            command.Parameters.Add(new SqlParameter("@Discription", updateRoomTypeDTO.Description));
            command.Parameters.Add(new SqlParameter("@ModifiedBy", "System"));

            var statusCode = new SqlParameter("@StatusCode", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            var  message = new SqlParameter("@Message", SqlDbType.VarChar ,255)
            {
                Direction = ParameterDirection.Output
            };

            command.Parameters.Add(statusCode);
            command.Parameters.Add(message);

            try
            {
                await conn.OpenAsync();
                await command.ExecuteNonQueryAsync();
                updateRoomTypeResponseDTO.Message = "Update the record sucessfully";
                updateRoomTypeResponseDTO.IsUpdated = (int)statusCode.Value == 0;
                return updateRoomTypeResponseDTO;

            }
            catch(Exception e)
            {
                updateRoomTypeResponseDTO.Message = e.Message;
                updateRoomTypeResponseDTO.IsUpdated =false;
                return updateRoomTypeResponseDTO;
            }
        }

        public async Task<CreateRoomTypeResponseDTO> CreateRoomTypeAsync(CreateRoomTypeDTO createRoomTypeDTO)
        {
            CreateRoomTypeResponseDTO createRoomTypeResponseDTO=new CreateRoomTypeResponseDTO();
            using var conn = sqlConnectionFactory.CreateConnection();

            using var command = new SqlCommand("spCreateRoomType", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@NewRoomTypeID", createRoomTypeDTO.RoomTypeId));
            command.Parameters.Add(new SqlParameter("@TypeName", createRoomTypeDTO.TypeName));
            command.Parameters.Add(new SqlParameter("@AccessibilityFeatures", createRoomTypeDTO.AccessibilityFeatures));

            command.Parameters.Add(new SqlParameter("@Description", createRoomTypeDTO.Description));
            command.Parameters.Add(new SqlParameter("@CreatedBy", "System"));

            var statusCode = new SqlParameter("@StatusCode", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            var message = new SqlParameter("@Message", SqlDbType.VarChar, 255)
            {
                Direction = ParameterDirection.Output
            };

            command.Parameters.Add(statusCode);
            command.Parameters.Add(message);

            try
            {
                var outputRoomTypeID = command.Parameters["@NewRoomTypeID"].Value;
                var newRoomID = outputRoomTypeID != DBNull.Value ? Convert.ToInt32(outputRoomTypeID) : 0;
                await conn.OpenAsync();
                await command.ExecuteNonQueryAsync();
                createRoomTypeResponseDTO.RoomTypeId = newRoomID;
                createRoomTypeResponseDTO.Message = "Created the Room Type record sucessfully";
                createRoomTypeResponseDTO.IsUpdated = (int)statusCode.Value == 0;
                return createRoomTypeResponseDTO;

            }
            catch (Exception e)
            {
                createRoomTypeResponseDTO.Message = e.Message;
                createRoomTypeResponseDTO.IsUpdated = false;
                return createRoomTypeResponseDTO;
            }

        }

    }
}