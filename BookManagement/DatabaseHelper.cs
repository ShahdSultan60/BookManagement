using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace BOOKMANAGEMENT
{





    public static class DatabaseHelper
    {
        // عدّل بيانات الاتصال حسب قاعدة بياناتك
        private static readonly string connectionString = @"Server=YOUR_SERVER_NAME;Database=YOUR_DATABASE_NAME;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}

