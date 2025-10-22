using EmployeeApp.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.EnterpriseServices;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace EmployeeApp.DAL
{
    public class EmployeeDAL
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["EmpDB"].ToString();

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            var employees = new List<Employee>();
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("sp_GetAllEmployees", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                await con.OpenAsync();
                SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                {
                    employees.Add(new Employee
                    {
                        Id = Convert.ToInt32(rdr["Id"]),
                        Name = rdr["Name"].ToString(),
                        Email = rdr["Email"].ToString(),
                        Salary = Convert.ToDecimal(rdr["Salary"]),
                        Department = rdr["Department"].ToString()
                    });
                }
                rdr.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving employees: " + ex.Message, ex);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }

            return employees;
        }
        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            Employee emp = null;
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("sp_GetEmployeeById", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            try
            {
                await con.OpenAsync();
                SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                if (await rdr.ReadAsync())
                {
                    emp = new Employee
                    {
                        Id = Convert.ToInt32(rdr["Id"]),
                        Name = rdr["Name"].ToString(),
                        Email = rdr["Email"].ToString(),
                        Salary = Convert.ToDecimal(rdr["Salary"]),
                        Department = rdr["Department"].ToString()
                    };
                }
                rdr.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving employee details: " + ex.Message, ex);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }

            return emp;
        }
        public async Task<bool> InsertEmployeeAsync(Employee emp)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("sp_InsertEmployee", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Email", emp.Email);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            cmd.Parameters.AddWithValue("@Department", emp.Department);

            try
            {
                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting employee: " + ex.Message, ex);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
        public async Task<bool> UpdateEmployeeAsync(Employee emp)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("sp_UpdateEmployee", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", emp.Id);
            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Email", emp.Email);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            cmd.Parameters.AddWithValue("@Department", emp.Department);

            try
            {
                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating employee: " + ex.Message, ex);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("sp_DeleteEmployee", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);

            try
            {
                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting employee: " + ex.Message, ex);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
    }
}