using Dapper;
using ECom.Interface;
using ECom.Models;
using ECom.Response_Dto;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;
using System.Diagnostics;

namespace ECom.Services
{
    public class RegisterServices : IRegister
    {
        private readonly IConfiguration configuration;
        public RegisterServices(IConfiguration _configuration)
        {
            configuration = _configuration;


        }

        public async Task<ResponseDto> savedata(Register register)
        {
            using var Conn = new SqlConnection(configuration.GetConnectionString("EComConn"));
            {
                var parameter = new DynamicParameters();
                parameter.Add("@Name", register.Name);
                parameter.Add("@Phone_No", register.Phone_No);
                parameter.Add("@Email", register.Email);
                parameter.Add("@Password", register.Password);
                var Res = await Conn.ExecuteAsync("insert into register(Name,Phone_No,Email,Password) Values (@Name,@Phone_No,@Email,@Password)", parameter);

            }
            ;
            return new ResponseDto(true,"Success");
        }

        public async Task<ResponseDto> updatedata(Register register,int ID)
        {
            using var Conn = new SqlConnection(configuration.GetConnectionString("EComConn"));
            {
                var parameter = new DynamicParameters();
                parameter.Add("@ID",ID);
                parameter.Add("@Name", register.Name);
                parameter.Add("@Phone_No", register.Phone_No);
                parameter.Add("@Email", register.Email);
                parameter.Add("@Password", register.Password);
                var Res = await Conn.ExecuteAsync("UPDATE Register SET Name = @Name, Phone_No = @Phone_No,Email = @Email,Password = @Password WHERE ID = @ID",parameter);

            }
           ;
            return new ResponseDto(true, "Updated Successfully");
        }

        public async Task<ResponseDto> getdata()
        {
            try
            {

                using var Connection = new SqlConnection(configuration.GetConnectionString("EComConn"));

                {
                    var Res = await Connection.QueryAsync<Register>("Select * from Register");

                    return new ResponseDto(Res);
                }
            }
            catch (Exception X )
            {

                throw new Exception("Error Occured during the Getdata",X);
            }
           
        }

        public async Task<ResponseDto> GetById(int ID)
        {
            try
            {

                using var Connection = new SqlConnection(configuration.GetConnectionString("EComConn"));
                {
                    var par = new DynamicParameters();
                    par.Add("@ID", ID);

                    var Res = await Connection.QueryAsync<Register>("Select * from Register where ID = @ID",par );

                    return new ResponseDto(Res);
                }
            }
            catch (Exception X)
            {

                throw new Exception("Error Occured during the Getdata", X);
            }

        }

        public async Task<ResponseDto> deletedata(int ID)
        {
            try
            {

                using var Connection = new SqlConnection(configuration.GetConnectionString("EComConn"));
                {
                    var par = new DynamicParameters();
                    par.Add("@ID", ID);

                    var Res = await Connection.QueryAsync<Register>("DELETE FROM Register where ID = @ID", par);

                    return new ResponseDto(Res); 
                    
                }
            }
            catch (Exception X)
            {

                throw new Exception("Error Occured during the Deletedata", X);
            }

        }

    }   

}
