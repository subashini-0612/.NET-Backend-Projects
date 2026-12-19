using Dapper;
using Dapper_1.Interface;
using Dapper_1.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Dapper_1.Service
{
    public class OrderService : IOrder
    {
        private readonly IConfiguration configuration;
        public OrderService(IConfiguration configuration_)
        {
            configuration = configuration_;
        }

        // Task1
        public async Task<ResponseDto> Task1()
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                var res = await conn.QueryAsync<Order_Model>("SpDecGetAll", commandType: System.Data.CommandType.StoredProcedure);
                return new ResponseDto(res);
            }
        }

        // Task2
        public async Task<ResponseDto> Task2()
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                var res = await conn.QueryAsync<Order_Model>("SpDec31", commandType: System.Data.CommandType.StoredProcedure);
                return new ResponseDto(res);
            }
        }

        // Task3
        public async Task<ResponseDto> Task3()
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                var res = await conn.QueryAsync<Order_Model>("Sp31Gr12", commandType: System.Data.CommandType.StoredProcedure);
                return new ResponseDto(res);
            }
        }

        // Task4
        public async Task<ResponseDto> Task4()
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                var res = await conn.QueryAsync<double>("SpDecTotalRevenue", commandType: System.Data.CommandType.StoredProcedure);
                return new ResponseDto(res);
            }
        }

        // Task5
        public async Task<ResponseDto> Task5()
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                var res = await conn.QueryAsync<double>("SpDecMaxAmount", commandType: System.Data.CommandType.StoredProcedure);
                return new ResponseDto(res);
            }
        }

        // Task6
        public async Task<ResponseDto> Task6()
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                var res = await conn.QueryAsync<CustomerRevenue_Model>("SpTotalAmount", commandType: System.Data.CommandType.StoredProcedure);
                return new ResponseDto(res);
            }
        }

        // Task7
        public async Task<ResponseDto> Task7()
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                var res = await conn.QueryAsync<CustomerRevenue_Model>("SpCustomerAbove1000", commandType: System.Data.CommandType.StoredProcedure);
                return new ResponseDto(res);
            }
        }

        // Task8
        public async Task<ResponseDto> Task8()
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                var res = await conn.QueryAsync<CustomerOrder_Model>("SpCustomerOrder", commandType: System.Data.CommandType.StoredProcedure);
                return new ResponseDto(res);
            }
        }



    }

}
