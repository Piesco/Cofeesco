using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace Madd.Repos
{
    public class Database
    {
        // 8 - 14 Traditional
        public static string ConnectionStringOldStyle { get; set; }
            = "Server=localhost;Port=3360;Database=db_tokopi;Uid=Root;Pwd=;";
        public static MySqlConnection GetConectionnOldStyle()
        {
            return new MySqlConnection(ConnectionStringOldStyle);
        }

        // Conection Pool
        private static MySqlConnectionStringBuilder DefaultBuilder => new()
        {
            Server = "localhost",
            Port = 3306,
            Database = "db_tokopi",
            UserID = "root",
            Password = "",
            Pooling = true,
            MinimumPoolSize = 0,
            MaximumPoolSize = 100,
            ConnectionLifeTime = 0,
            ConnectionTimeout = 15,
        };
        public static string? ConnectionString {  get; set; }
        public static MySqlConnection GetConnection()
        {
            var cs = ConnectionString ?? DefaultBuilder.ConnectionString;
            return new MySqlConnection(cs);
        }
        public static async Task<MySqlConnection> GetOpenConnectionAsync()
        {
            var conn = GetConnection();
            await conn.OpenAsync();
            return conn;
        }
    }
}
