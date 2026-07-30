using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;



namespace Summit.Capacitacion.Data.Helpers
{
    public static class HelpData
    {
        private static string _connectionString;

        public static void Configure(string connectionString)
        {
            _connectionString = connectionString;
        }

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }
    }
}