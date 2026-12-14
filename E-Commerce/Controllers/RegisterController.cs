using ECom.Interface;
using ECom.Models;
using ECom.Response_Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace ECom.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly IRegister _register;
        public RegisterController(IRegister register)
        {
            _register = register;
            
        }

        [HttpPost("Save_RegisterDetails")]
        public async Task<ResponseDto> SaveData(Register register)
        {
            return await _register.savedata(register);
        }

        [HttpPut("Update_RegisterDetails")]

        public async Task<ResponseDto> Updatedata(Register register, int ID)
        {
            return await _register.updatedata(register,ID);

        }

        [HttpGet("Get_Data")]

        public async Task<ResponseDto> Getdata()

        {
            return await _register.getdata();

        }

        [HttpGet("GetById")]

        public async Task<ResponseDto> getById(int ID)
        {
            return await _register.GetById(ID);

        }

        [HttpDelete("Delete")]

        public async Task<ResponseDto> Deletedata(int ID)
        {
            return await _register.deletedata(ID);

        }

        





    }
}
