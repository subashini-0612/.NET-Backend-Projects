
using Ado_SP.Models;

namespace Ado_SP.Interface
{
    public interface ICompany
    {
        Task<ResponseDto> Task1();
        Task<ResponseDto> Task2(Employees_Model mod);
        Task<ResponseDto> Task3(Salary_Model mod);
        Task<ResponseDto> Task4(Project_Model mod);
        Task<ResponseDto> Task5(EmployeeProject_Model mod);
        Task<ResponseDto> Task6();
        Task<ResponseDto> Task7();
        Task<ResponseDto> Task8(int deptId);
    }
}
