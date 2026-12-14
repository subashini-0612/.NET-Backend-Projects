using BusBooking.Interface;
using BusBooking.Models;
using BusBooking.Response_Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static System.Net.WebRequestMethods;

namespace BusBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly IBooking _booking;

        public BookingController(IBooking booking)
        {
            _booking = booking;
        }



        [HttpPost]
        [Route("Login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest login)
        {
            if (login.LoginName == "Admin" && login.Password == "Admin@123")
            {
                var token = GenerateToken();
                return Ok(new { token });
            }

            return Unauthorized("Invalid credentials");
        }

        // ✅ TOKEN generation
        private string GenerateToken()
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("MySuperSecretKey1234567890!@#%^Z"));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "Admin")
            };

            var token = new JwtSecurityToken(
                issuer: "https://localhost:7240",
                audience:"https://localhost:7240",
        claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



        [HttpPost("SaveData")]
        [Authorize]

        public async Task<ResponseDto> Savedata(Booking booking)
        {
            return await _booking.savedata(booking);
        }

        [HttpGet("GetData")]
        [Authorize]

        public async Task<ResponseDto> Getdata()
        {
            return await _booking.getdata();
        }

        [HttpPut("Updatedata/{Id}")]
        [Authorize]

        public async Task<ResponseDto> Updatedata(Booking booking, int Id)
        {
            return await _booking.updatedata(booking, Id);

        }


        [HttpGet("GetById/{Id}")]
        [Authorize]

        public async Task<ResponseDto> getById(int Id)
        {
            return await _booking.GetById(Id);
        }

        [HttpDelete("Deletedata/{Id}")]
        [Authorize]
        public async Task<ResponseDto> Deletedata(int Id)
        {
            return await _booking.deletedata(Id);
        }

    }

    

}