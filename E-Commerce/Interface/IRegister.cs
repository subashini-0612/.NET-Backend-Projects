using ECom.Models;
using ECom.Response_Dto;
using Microsoft.AspNetCore.Mvc;

namespace ECom.Interface
{
    public interface IRegister
    {
        Task<ResponseDto> deletedata(int iD);
        Task<ResponseDto> GetById(int iD);
        Task<ResponseDto> getdata();
        Task<ResponseDto> savedata(Register register);
        Task<ResponseDto> updatedata(Register register, int iD);
    }
}
