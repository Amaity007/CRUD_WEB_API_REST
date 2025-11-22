using CRUD_WEB_API_REST.DAO.InterfaceDAO;
using CRUD_WEB_API_REST.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using CRUD_WEB_API_REST.Database;

namespace CRUD_WEB_API_REST.DAO.ImplementsDAO
{
    public class EmployeeDAO : IEmployeeDAO
    {
        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            var list = new List<Employee>();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string Query = @"SELECT * FROM Employees";
                SqlCommand cmd = new SqlCommand(Query, con);
                await con.OpenAsync();
                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                while (await dr.ReadAsync())
                {
                    list.Add(new Employee
                    {
                        Id = dr.GetInt32(dr.GetOrdinal("Id")),
                        Name = dr["Name"].ToString(),
                        Email = dr["Email"].ToString(),
                        Department = dr["Department"].ToString(),
                        Salary = Convert.ToDecimal(dr["Salary"])
                    });
                }
            }

            return list;
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            Employee emp = null;

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string Query = @"SELECT * FROM Employees WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(Query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                await con.OpenAsync();
                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                if (await dr.ReadAsync())
                {
                    emp = new Employee
                    {
                        Id = dr.GetInt32(dr.GetOrdinal("Id")),
                        Name = dr["Name"].ToString(),
                        Email = dr["Email"].ToString(),
                        Department = dr["Department"].ToString(),
                        Salary = Convert.ToDecimal(dr["Salary"])
                    };
                }
            }

            return emp;
        }

        public async Task<bool> InsertAsync(Employee emp)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string Query = @"INSERT INTO Employees (Name, Email, Department, Salary)
                      VALUES (@Name, @Email, @Department, @Salary)";
                SqlCommand cmd = new SqlCommand(Query, con);

                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Email", emp.Email);
                cmd.Parameters.AddWithValue("@Department", emp.Department);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);

                await con.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        public async Task<bool> UpdateAsync(Employee emp)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string Query = @"UPDATE Employees 
                      SET Name=@Name, Email=@Email, Department=@Department, Salary=@Salary 
                      WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(Query, con);

                cmd.Parameters.AddWithValue("@Id", emp.Id);
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Email", emp.Email);
                cmd.Parameters.AddWithValue("@Department", emp.Department);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);

                await con.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string Query = @"DELETE FROM Employees WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(Query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                await con.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }
    }
}