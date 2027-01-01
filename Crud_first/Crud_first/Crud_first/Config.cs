using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Crud_first
{
    internal class Config
    {
        private static string connection =
            " server = localhost; " +
            " port = 3306; " +
            " database = belajar_c#; " +
            " uid = root; " +
            " pwd = ;";

        public static MySqlConnection GetSqlConnection()
        {
            return new MySqlConnection (connection);
        }
    }
}
