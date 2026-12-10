using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public static class DbConnection
    {
        private static string connectionString =
            ConfigurationManager.ConnectionStrings["LibraryDB"].ConnectionString;

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}