using System;
using Microsoft.Data.Sqlite;

namespace BookLibrary
{
    public static class Database
    {
        public static void Initialize(string connectionString)
        {
            using var connection = new SqliteConnection(connectionString);
            try
            {
                connection.Open();
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Books (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        Author TEXT,
                        Year INTEGER,
                        Price REAL
                    );";

                using var command = new SqliteCommand(sql, connection);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка БД: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }
    }
}