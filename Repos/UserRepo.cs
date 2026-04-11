using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Madd.Models;

namespace Madd.Repos
{
    public class UserRepo
    {
        public async Task<int> CreateAsync(User user)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO transaction" +
                "(code,nama,phone,username,password,email)" +
                "VALUES" +
                "(@code,@nama,@phone,@username,@password,@email)" +
                "SELECET LAST_INSERT_ID()";
            cmd.Parameters.AddWithValue("@code", user.Code);
            cmd.Parameters.AddWithValue("@name", (object)user.Name ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@phone", (object)user.Phone ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@username", (object)user.Username ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@password", (object)user.Password ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@email", (object)user.Email ?? System.DBNull.Value);
            var id = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(id);
        }

         public async Task<bool> UpdateAsync(User user)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE transaction SET code=@code,nama=@nama,phone=@phone,username=@username,password=@password,email=@email";
            cmd.Parameters.AddWithValue("@code", user.Code);
            cmd.Parameters.AddWithValue("@name", (object)user.Name ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@phone", (object)user.Phone ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@username", (object)user.Username ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@password", (object)user.Password ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@email", (object)user.Email ?? System.DBNull.Value);
            var affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }
    }
}
