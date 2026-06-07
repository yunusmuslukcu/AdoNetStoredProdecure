using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace AdoNetStoredProdecureProject
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["HastaneDBConnection"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
