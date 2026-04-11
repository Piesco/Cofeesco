using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Madd.Models;

namespace Madd.Repos
{
    public class TransactionRepo
    {
        public async Task<int> CreateAsync(Transaction transaction)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO transaction" +
                "(code,n_menu,transaction_date,discount,subtotal,tax_rate,tax,total,paid,change)" +
                "VALUES" +
                "(@code,@n_menu,@transaction_date,@discount,@subtotal,@tax_rate,@tax,@total,@paid,@change)" +
                "SELECT LAST_INSERT();";
            cmd.Parameters.AddWithValue("@code", transaction.Code);
            cmd.Parameters.AddWithValue("@n_menu", (object)transaction.NMenu ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@transaction_date", (object)transaction.TransactionDate ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@subtotal", (object)transaction.Subtotal ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@discount", (object)transaction.Discount ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@tax_rate", (object)transaction.TaxRate ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@tax", (object)transaction.Tax ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@total", (object)transaction.Total ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@paid", (object)transaction.Paid ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@change", (object)transaction.Change ?? System.DBNull.Value);
            var id = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(id);
        }

        public async Task<bool> UpdateAsync(Transaction transaction)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE transaction SET code=@code,n_menu=@n_menu,transaction=@transaction_date,discount=@discount,subtotal=@subtotal,tax_rate=@tax_rate,tax=@tax,total=@total,paid=@paid,change=@change WHERE id_transaction=@id";
            cmd.Parameters.AddWithValue("@code", transaction.Code);
            cmd.Parameters.AddWithValue("@n_menu", (object)transaction.NMenu ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@transaction_date", (object)transaction.TransactionDate ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@subtotal", (object)transaction.Subtotal ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@discount", (object)transaction.Discount ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@tax_rate", (object)transaction.TaxRate ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@tax", (object)transaction.Tax ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@total", (object)transaction.Total ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@paid", (object)transaction.Paid ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@change", (object)transaction.Change ?? System.DBNull.Value);
            var affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }
    

    }
}
