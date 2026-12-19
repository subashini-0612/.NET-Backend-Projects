using Ado_SP.Interface;
using Ado_SP.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Ado_SP.Service
{
    public class CompanyService : ICompany
    {
        private readonly IConfiguration configuration;
        public CompanyService(IConfiguration configuration_)
        {
           configuration = configuration_; 
        }

        // Task-1 GetAll
        public async Task<ResponseDto>Task1()
        {
            List<EmployeeDept_Model> list = new List<EmployeeDept_Model>();
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                conn.Open();
                var query = "Sp_Employeedept_getall";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                SqlDataReader reader = cmd.ExecuteReader();

                while(reader.Read())
                {
                    EmployeeDept_Model model = new EmployeeDept_Model()
                    {
                        DeptId = Convert.ToInt32(reader["DeptId"]),
                        DeptName = reader["DeptName"].ToString()
                    };
                    list.Add(model);
                }
            }

            return new ResponseDto(list);

        }

        // Task-2 Insert
        public async Task<ResponseDto> Task2(Employees_Model mod)
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                conn.Open();
                var query = "Sp_EmployeesPost";
                SqlCommand cmd=new SqlCommand(query, conn);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeName", mod.EmployeeName);
                cmd.Parameters.AddWithValue("@EmployeeDept_Id", mod.EmployeeDept_Id);
                cmd.ExecuteNonQuery();
            }
            return new ResponseDto(true, "Data inserted successfully");
        }

        // Task-3 Salary Insert
        public async Task<ResponseDto> Task3(Salary_Model mod)
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                conn.Open();

                var query = "Sp_SalaryPost";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Salary_EmployeeId", mod.Salary_EmployeeId);
                cmd.Parameters.AddWithValue("@Salary", mod.Salary);

                cmd.ExecuteNonQuery();
            }

            return new ResponseDto(true, "Salary inserted successfully");
        }

        // Task-4 Project Insert
        public async Task<ResponseDto> Task4(Project_Model mod)
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                conn.Open();

                var query = "Sp_ProjectPost";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProjectName", mod.ProjectName);
                cmd.Parameters.AddWithValue("@Is_Active", mod.Is_Active);

                cmd.ExecuteNonQuery();
            }

            return new ResponseDto(true, "Project inserted successfully");
        }

        // Task-5 EmployeeProject Insert
        public async Task<ResponseDto> Task5(EmployeeProject_Model mod)
        {
            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                conn.Open();

                var query = "Sp_EmployeeProjectPost";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", mod.Id);
                cmd.Parameters.AddWithValue("@PrjctId", mod.PrjctId);

                cmd.ExecuteNonQuery();
            }

            return new ResponseDto(true, "Employee project inserted successfully");
        }

        // Task-6 Employees Above Average Salary
        public async Task<ResponseDto> Task6()
        {
            List<EmployeeSalaryDetails_Model> list = new List<EmployeeSalaryDetails_Model>();

            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                conn.Open();

                var query = "Sp_Employee_AboveAverageSalary";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    EmployeeSalaryDetails_Model model = new EmployeeSalaryDetails_Model()
                    {
                        EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                        EmployeeName = reader["EmployeeName"].ToString(),
                        DeptName = reader["DeptName"].ToString(),
                        Salary = Convert.ToInt64(reader["Salary"])
                    };

                    list.Add(model);
                }
            }

            return new ResponseDto(list);
        }

        // Task-7 Employees With Highest Salary
        public async Task<ResponseDto> Task7()
        {
            List<EmployeeSalaryDetails_Model> list = new List<EmployeeSalaryDetails_Model>();

            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                conn.Open();

                var query = "Sp_Employee_HighestSalary";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    EmployeeSalaryDetails_Model model = new EmployeeSalaryDetails_Model()
                    {
                        EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                        EmployeeName = reader["EmployeeName"].ToString(),
                        DeptName = reader["DeptName"].ToString(),
                        Salary = Convert.ToInt64(reader["Salary"])
                    };

                    list.Add(model);
                }
            }

            return new ResponseDto(list);
        }

        // Task-8 Employees By Department
        public async Task<ResponseDto> Task8(int DeptId)
        {
            List<EmployeeDepartmentDetails_Model> list = new List<EmployeeDepartmentDetails_Model>();

            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("DbConn")))
            {
                conn.Open();

                var query = "Sp_Employee_ByDepartment";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DeptId", DeptId);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    EmployeeDepartmentDetails_Model model = new EmployeeDepartmentDetails_Model()
                    {
                        EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                        EmployeeName = reader["EmployeeName"].ToString(),
                        DeptId = Convert.ToInt32(reader["DeptId"]),
                        DeptName = reader["DeptName"].ToString()
                    };

                    list.Add(model);
                }
            }

            return new ResponseDto(list);
        }
    }
}
