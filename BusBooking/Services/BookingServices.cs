using BusBooking.Interface;
using BusBooking.Models;
using BusBooking.Response_Dto;
using BusBooking.Response_Dto;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace BusBooking.Services
{
    public class BookingServices : IBooking
    {
        private readonly IConfiguration configuration;

        public BookingServices(IConfiguration _configuration)
        {
               configuration = _configuration;
        }

        public async Task<ResponseDto> savedata(Booking booking)
        {
            using var Conn = new SqlConnection(configuration.GetConnectionString("BusBookingConn"));
            {
                var par = new DynamicParameters();
                par.Add("@Name", booking.Name);
                par.Add("@PhoneNo", booking.PhoneNo);
                par.Add("@Route", booking.Route);
                par.Add("@TravelDate", booking.TravelDate);
                var Res = await Conn.ExecuteAsync("spBooking", par, commandType:CommandType.StoredProcedure);

            }
            ;
            return new ResponseDto(true, "Success");
        }

        public async Task<ResponseDto> getdata()
        {
            try
            {
                using var Conn = new SqlConnection(configuration.GetConnectionString("BusBookingConn"));
                {
                    var Res = await Conn.QueryAsync<Booking>("spBookingGetdata",commandType:CommandType.StoredProcedure);
                    return new ResponseDto(Res);
                                                                     

                }

            }
            catch (Exception X)
            {
                throw new Exception("Error occured during the Getdata");

              
            }
        }

        public async Task<ResponseDto> updatedata(Booking booking, int Id)
        {
            using var Conn = new SqlConnection(configuration.GetConnectionString("BusBookingConn"));
            {
                var par = new DynamicParameters();
                par.Add("@Id", booking.Id);
                par.Add("@Name", booking.Name);
                par.Add("@PhoneNo", booking.PhoneNo);
                par.Add("@Route", booking.Route);
                par.Add("@TravelDate", booking.TravelDate);
                var Res = await Conn.ExecuteAsync("spUpdatedata", par,commandType:CommandType.StoredProcedure);
            }

            return new ResponseDto(true, "Updated Successfully");
        }

      

        public async Task<ResponseDto> GetById(int Id)
        {
            try
            {
                using var Conn = new SqlConnection(configuration.GetConnectionString("BusBookingConn"));
                {
                    var par = new DynamicParameters();
                    par.Add("@Id", Id);

                    var Res = await Conn.QueryAsync<Booking>("spGetById", par,commandType:CommandType.StoredProcedure);
                    return new ResponseDto(Res);
                }

            }
            catch (Exception X)
            {
                throw new Exception("Error Occurred during the deletedata", X);
            }

        }
        public async Task<ResponseDto>deletedata(int Id)
        {
            try
            {
                using var Conn = new SqlConnection(configuration.GetConnectionString("BusBookingConn"));

                {
                    var par = new DynamicParameters();
                    par.Add("@Id", Id);

                    var Res = await Conn.QueryAsync<Booking>("spDeletedata", par,commandType:CommandType.StoredProcedure);
                    return new ResponseDto(Res);
                    
                }

            }
            catch (Exception X)
            {
                throw new Exception("Error occured during deleting data", X);
            }
        }
    }
        

}
