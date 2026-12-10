using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace LabWork7
{
    public class DatabaseContext
    {
        private readonly string _connectionString;
        public DatabaseContext(string server, string database, string login, string password)
        {
            _connectionString =
                "Initial Catalog :mssql" +
                "User Id:ispp55" +
                "Password:5502" +
                "TrustServerSertificate:true";
        }
        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
        DatabaseContext context;
    }
}
