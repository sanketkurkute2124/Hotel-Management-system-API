using HotelBooking_API.Connection;
using HotelBooking_API.DTOs.AminitiesDTOs;
using HotelBooking_API.DTOs.RoomDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HotelBooking_API.Repository
{
    public class RoomRepository
    {
        private readonly SqlConnectionFactory sqlConnectionFactory;
        public RoomRepository(SqlConnectionFactory sqlConnectionFactory)
        {
            this.sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<CreateRoomResponseDTO> createRoomAsync(CreateRoomDTO createRoomDTO)
        {
            var con = sqlConnectionFactory.CreateConnection();
            CreateRoomResponseDTO createRoomResponseDTO = new CreateRoomResponseDTO();
            var command = new SqlCommand("spCreateRoom", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@RoomNumber", createRoomDTO.RoomNumber);
            command.Parameters.AddWithValue("@RoomTypeID", createRoomDTO.RoomTypeID);
            command.Parameters.AddWithValue("@Price", createRoomDTO.Price);
            command.Parameters.AddWithValue("@BedType", createRoomDTO.BedType);
            command.Parameters.AddWithValue("@ViewType", createRoomDTO.ViewType);
            command.Parameters.AddWithValue("@Status", createRoomDTO.Status);
            command.Parameters.AddWithValue("@IsActive", createRoomDTO.IsActive);
            command.Parameters.AddWithValue("@CreatedBy", "System");
            command.Parameters.Add("@NewRoomID", SqlDbType.Int).Direction = ParameterDirection.Output;
            command.Parameters.Add("@StatusCode", SqlDbType.Int).Direction = ParameterDirection.Output;
            command.Parameters.Add("@Message", SqlDbType.NVarChar,255).Direction = ParameterDirection.Output;            
            try
            {
                var outputRoomID = command.Parameters["@NewRoomID"].Value;
                var newRoomID = outputRoomID != DBNull.Value ? Convert.ToInt32(outputRoomID) : 0;
                await con.OpenAsync();
                await command.ExecuteNonQueryAsync();   
                createRoomResponseDTO.NewRoomID = newRoomID;
                createRoomResponseDTO.StatusCode = Convert.ToInt32(command.Parameters["@StatusCode"].Value);
                createRoomResponseDTO.Message = Convert.ToString(command.Parameters["@Message"].Value);
                return createRoomResponseDTO;
            }
            catch (SqlException ex)
            {
                createRoomResponseDTO.Message = ex.Message;
                throw new Exception($"Error creating room: {ex.Message}", ex);
            }
        }


        public async Task<DeleteRoomResponseDTO> DeleteRoomAsync(int ID)
        {
            DeleteRoomResponseDTO deleteRoomResponseDTO = new DeleteRoomResponseDTO();  
            var con=sqlConnectionFactory.CreateConnection();
            DeleteAminityResponseDTO deleteAminityResponseDTO = new DeleteAminityResponseDTO();
            var command = new SqlCommand("spDeleteRoom", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                command.Parameters.AddWithValue("@RoomID", ID);
                command.Parameters.Add("@StatusCode", SqlDbType.Int).Direction = ParameterDirection.Output;
                command.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
                var Message = Convert.ToString(command.Parameters["@Message"].Value);
                if (!string.IsNullOrEmpty(Message))
                {
                    deleteRoomResponseDTO.RoomID = ID;
                    deleteRoomResponseDTO.Message = Convert.ToString(command.Parameters["@Message"].Value);
                    deleteRoomResponseDTO.StatusCode = Convert.ToInt32(command.Parameters["@StatusCode"].Value);
                    return deleteRoomResponseDTO;
                }
                deleteRoomResponseDTO.Message = Convert.ToString(command.Parameters["@Message"].Value);
                deleteRoomResponseDTO.StatusCode = Convert.ToInt32(command.Parameters["@StatusCode"].Value);
                return deleteRoomResponseDTO;
            }
            catch (Exception ex)
            {
                {
                    deleteRoomResponseDTO.Message = Convert.ToString(command.Parameters["@Message"].Value);
                    deleteRoomResponseDTO.StatusCode = Convert.ToInt32(command.Parameters["@StatusCode"].Value);
                    return deleteRoomResponseDTO;
                }
            }
        }

        public async Task<UpdateRoomResponseDTO> updateRoomAsync(UpdateRoomDTO updateRoomDTO)
        {
            var con = sqlConnectionFactory.CreateConnection();
            var command = new SqlCommand("spUpdateRoom", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            //UpdateRoomResponseDTO updateRoomResponseDTO= new UpdateRoomResponseDTO()
            //{
               
            //}; 
            command.Parameters.AddWithValue("@RoomID",updateRoomDTO.RoomID);
            command.Parameters.AddWithValue("@RoomNumber", updateRoomDTO.RoomNumber);
            command.Parameters.AddWithValue("@RoomTypeID", updateRoomDTO.RoomTypeID);
            command.Parameters.AddWithValue("@Price", updateRoomDTO.Price);
            command.Parameters.AddWithValue("@BedType", updateRoomDTO.BedType);
            command.Parameters.AddWithValue("@ViewType", updateRoomDTO.ViewType);
            command.Parameters.AddWithValue("@Status", updateRoomDTO.Status);
            command.Parameters.AddWithValue("@IsActive", updateRoomDTO.IsActive);
            command.Parameters.AddWithValue("@ModeifiedBy", updateRoomDTO.ModifiedBy);
            command.Parameters.Add("@StatusCode", SqlDbType.Int).Direction = ParameterDirection.Output;
            command.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;          
            try
            {
                con.OpenAsync();
                command.ExecuteNonQueryAsync();
                return new UpdateRoomResponseDTO
                {
                    RoomID = updateRoomDTO.RoomID,
                    IsUpdated = (int)command.Parameters["@StatusCode"].Value == 0,
                    Message = Convert.ToString(command.Parameters["@Message"].Value)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating room: {ex.Message}", ex);
            }
        }
    }
}
