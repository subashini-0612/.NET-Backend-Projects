using Ado_SP.Interface;
using Ado_SP.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ado_SP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompany comp;
        public CompanyController(ICompany comp_)
        {
            comp = comp_;
        }

        // Task-1 Sp_Employeedept_getall

        [HttpGet("Task-1")]
        public async Task<ResponseDto>Task1()
        {
            return await comp.Task1();
        }

        // Task-2 Sp_EmployeesPost
        [HttpPost("Task-2")]
        public async Task<ResponseDto>Task2(Employees_Model mod)
        {
            return await comp.Task2(mod);
        }

        // Task-3 Sp_SalaryPost
        [HttpPost("Task-3")]
        public async Task<ResponseDto> Task3(Salary_Model mod)
        {
            return await comp.Task3(mod);
        }

        // Task-4 Sp_ProjectPost
        [HttpPost("Task-4")]
        public async Task<ResponseDto> Task4(Project_Model mod)
        {
            return await comp.Task4(mod);
        }

        // Task-5 Sp_EmployeeProjectPost
        [HttpPost("Task-5")]
        public async Task<ResponseDto> Task5(EmployeeProject_Model mod)
        {
            return await comp.Task5(mod);
        }

        // Task-6 Above Average Salary
        [HttpGet("Task-6")]
        public async Task<ResponseDto> Task6()
        {
            return await comp.Task6();
        }

        // Task-7 Highest Salary
        [HttpGet("Task-7")]
        public async Task<ResponseDto> Task7()
        {
            return await comp.Task7();
        }

        // Task-8 Employees By Department
        [HttpGet("Task-8}")]
        public async Task<ResponseDto> Task8(int DeptId)
        {
            return await comp.Task8(DeptId);
        }
    }

}
