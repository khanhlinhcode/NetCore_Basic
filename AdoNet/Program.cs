using System.Data.Common;
using System.Data.SqlClient;
namespace AdoNet
{
    class Program
    {
        static void Main(string[] args)
        {
            // var sqlstringBuilder = new SqlConnectionStringBuilder();
            var sqlstringBuilder = new MySql.Data.MySqlClient.MySqlConnectionStringBuilder();

            sqlstringBuilder["Server"] = "127.0.0.1"; // không ghi ,3307 ở đây
            sqlstringBuilder["Port"] = "3307";
            sqlstringBuilder["Database"] = "MyDatabase";
            sqlstringBuilder["User Id"] = "root";
            sqlstringBuilder["Password"] = "abc123";
            sqlstringBuilder["SslMode"] = "Disabled";
            var sqlStringConnection = sqlstringBuilder.ToString();
            // var sqlStringConnection ="Server=127.0.0.1,14330;Database=xtlab;User Id=sa;Password=Password123!;Encrypt=False;TrustServerCertificate=True;";
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(sqlStringConnection);
            Console.WriteLine(connection.State);
            connection.Open();
            Console.WriteLine("Connection opened successfully.");
            // truy van
            using DbCommand command = connection.CreateCommand();
            command.Connection = connection;
            command.CommandText = "SELECT * FROM Sanpham LIMIT 10";
            var datareader = command.ExecuteReader();
            while (datareader.Read())
            {
                Console.WriteLine($"{datareader["TenSanpham"],10} gia{datareader["Gia"],10}");
            }

            connection.Close();
        }
    }
}
