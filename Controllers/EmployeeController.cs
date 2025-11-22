using CRUD_WEB_API_REST.DAO.InterfaceDAO;
using CRUD_WEB_API_REST.DAO.ObjectFactory;
using CRUD_WEB_API_REST.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace CRUD_WEB_API_REST.Controllers
{
    [RoutePrefix("api/employee")]
    public class EmployeeController : ApiController
    {
        private readonly IEmployeeDAO dao = ObjectFactory.GetEmployeeDAO();
        //TO DO: Secure this api through Authententication and Developer Id system.
        [HttpGet]
        [Route("")]
        public async Task<IEnumerable<Employee>> GetAll()
        {
            return await dao.GetAllAsync();
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> GetById(int id)
        {
            var emp = await dao.GetByIdAsync(id);
            if(emp == null)
            {
                return NotFound();
            }
            return Ok(emp);
        }

        [HttpPost]
        [Route("")]
        public async Task<IHttpActionResult> Insert([FromBody] Employee emp)
        {
            bool added = await dao.InsertAsync(emp);
            if(added)
            {
                return Ok(new {success = true, message = "Employee added successfully."});
            }
            return BadRequest("Insert Failed.");
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> Update(int id, [FromBody] Employee emp)
        {
            emp.Id = id;
            bool updated = await dao.UpdateAsync(emp);
            if (updated)
            {
                return Ok(new {success = true, message = "Employee updated successfully."});
            }
            return BadRequest("Update Failed.");
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> Delete(int id)
        {
            bool deleted  = await dao.DeleteAsync(id);
            if (deleted)
            {
                return Ok(new {success = true, message = "Employee deleted successfully."});
            }
            return BadRequest("Delete Failed.");
        }
    }
}