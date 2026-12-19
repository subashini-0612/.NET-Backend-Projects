using Dapper_1.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Dapper_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrder order;
        public OrderController(IOrder order_)
        {
            order = order_;
        }

        // Task-1 Get
        [HttpGet("Task1")]
        public async Task<ResponseDto>Task1()
        {
            return await order.Task1();
        }

        // Task-2 Get
        [HttpGet("Task2")]
        public async Task<ResponseDto> Task2()
        {
            return await order.Task2();
        }

        // Task-3 Get
        [HttpGet("Task3")]
        public async Task<ResponseDto> Task3()
        {
            return await order.Task3();
        }

        // Task-4 Get
        [HttpGet("Task4")]
        public async Task<ResponseDto> Task4()
        {
            return await order.Task4();
        }

        // Task-5 Get
        [HttpGet("Task5")]
        public async Task<ResponseDto> Task5()
        {
            return await order.Task5();
        }

        // Task-6 Get
        [HttpGet("Task6")]
        public async Task<ResponseDto> Task6()
        {
            return await order.Task6();
        }

        // Task-7 Get
        [HttpGet("Task7")]
        public async Task<ResponseDto> Task7()
        {
            return await order.Task7();
        }

        // Task-8 Get
        [HttpGet("Task8")]
        public async Task<ResponseDto> Task8()
        {
            return await order.Task8();
        }
    }
     
}
