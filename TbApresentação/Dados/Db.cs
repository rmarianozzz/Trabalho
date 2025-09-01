using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Senai.TbApresentação.Dados
{
    public class Db
    {
        public static string ConnectionString { get; set; }
        public static IDbConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}