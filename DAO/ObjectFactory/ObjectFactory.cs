using CRUD_WEB_API_REST.DAO.InterfaceDAO;
using CRUD_WEB_API_REST.DAO.ImplementsDAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CRUD_WEB_API_REST.DAO.ObjectFactory
{
    public static class ObjectFactory
    {
        public static IEmployeeDAO GetEmployeeDAO()
        {
            return new EmployeeDAO();
        }
    }
}