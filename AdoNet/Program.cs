using System;
using System.Data.Common;
using MySql.Data.MySqlClient;

namespace AdoNet;

internal static class Program
{
    private static void Main()
    {
        // Credentials are supplied at runtime; do not commit real passwords.
        var password = Environment.GetEnvironmentVariable("ADO_NET_DB_PASSWORD");
        if (string.IsNullOrWhiteSpace(password))
        {
            Console.Error.WriteLine("Missing ADO_NET_DB_PASSWORD. See README.md for local setup.");
            Environment.ExitCode = 1;
            return;
        }

        var connectionSettings = new MySqlConnectionStringBuilder
        {
            Server = Environment.GetEnvironmentVariable("ADO_NET_DB_HOST") ?? "127.0.0.1",
            Database = Environment.GetEnvironmentVariable("ADO_NET_DB_NAME") ?? "MyDatabase",
            UserID = Environment.GetEnvironmentVariable("ADO_NET_DB_USER") ?? "net_demo",
            Password = password
        };
        connectionSettings.Port = uint.TryParse(Environment.GetEnvironmentVariable("ADO_NET_DB_PORT"), out var port) ? port : 3307;

        try
        {
            using var connection = new MySqlConnection(connectionSettings.ConnectionString);
            connection.Open();

            using DbCommand command = connection.CreateCommand();
            command.CommandText = "SELECT TenSanpham, Gia FROM Sanpham LIMIT 10";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"{reader["TenSanpham"]}: {reader["Gia"]}");
            }
        }
        catch (MySqlException exception)
        {
            Console.Error.WriteLine($"MySQL connection/query failed (code {exception.Number}). Check local database configuration.");
            Environment.ExitCode = 1;
        }
    }
}
