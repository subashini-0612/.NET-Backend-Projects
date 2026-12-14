using BusBooking.Models;
using BusBooking.Response_Dto;

namespace BusBooking.Interface
{
    public interface IBooking
    {
       Task<ResponseDto> savedata(Booking booking);
       Task<ResponseDto> getdata();
       Task<ResponseDto> updatedata(Booking booking,int Id);
       Task<ResponseDto>GetById( int Id);
       Task<ResponseDto>deletedata(int Id);
    }
}
