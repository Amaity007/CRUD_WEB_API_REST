using CRUD_WEB_API_REST.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_WEB_API_REST.DAO.InterfaceDAO
{
    public interface IEmployeeDAO
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task<bool> InsertAsync(Employee emp);
        Task<bool> UpdateAsync(Employee emp);
        Task<bool> DeleteAsync(int id);
    }
}
