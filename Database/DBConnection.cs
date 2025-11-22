using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace CRUD_WEB_API_REST.Database
{
    public class DBConnection
    {
        private static readonly string _connectionString = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}