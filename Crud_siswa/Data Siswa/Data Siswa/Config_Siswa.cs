using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data_Siswa
{
    internal class Config_Siswa
    {
        private static string config =
            " server = localhost; " +
            " port = 3306; " +
            " database = belajar_c#; " +
            " uid = root; " +
            " pwd = ; ";

        public static MySqlConnection GetSqlConnection()
        {
            return new MySqlConnection(config);
        }
    }
}
