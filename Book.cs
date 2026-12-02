using System;
using Microsoft.Data.Sqlite;

namespace BookLibrary
{
    public class Book
    {
        private readonly string _connStr;
        public Book(string connectionString) => _connStr = connectionString;

        public void AddBook(string title, string author, int year, double price) =>
            ExecuteNonQuery(
                "INSERT INTO Books (Title, Author, Year, Price) VALUES (@t, @a, @y, @p)",
                cmd => {
                    cmd.Parameters.AddWithValue("@t", title);
                    cmd.Parameters.AddWithValue("@a", string.IsNullOrWhiteSpace(author) ? DBNull.Value : author);
                    cmd.Parameters.AddWithValue("@y", year);
                    cmd.Parameters.AddWithValue("@p", price);
                }, "Книга добавлена!");

        public void ShowAllBooks() =>
            ExecuteReader("SELECT * FROM Books", null);

        public void FindByAuthor(string author) =>
            ExecuteReader("SELECT * FROM Books WHERE Author LIKE @a",
                cmd => cmd.Parameters.AddWithValue("@a", $"%{author}%"));

        public void UpdatePrice(int id, double newPrice) =>
            ExecuteNonQuery("UPDATE Books SET Price = @p WHERE Id = @id",
                cmd => {
                    cmd.Parameters.AddWithValue("@p", newPrice);
                    cmd.Parameters.AddWithValue("@id", id);
                }, "Цена обновлена!");

        public void DeleteBook(int id) =>
            ExecuteNonQuery("DELETE FROM Books WHERE Id = @id",
                cmd => cmd.Parameters.AddWithValue("@id", id), "Книга удалена!");

        public void ShowBooksByPriceRange(double min, double max) =>
            ExecuteReader("SELECT * FROM Books WHERE Price BETWEEN @min AND @max ORDER BY Year",
                cmd => {
                    cmd.Parameters.AddWithValue("@min", min);
                    cmd.Parameters.AddWithValue("@max", max);
                });

        private void ExecuteNonQuery(string sql, Action<SqliteCommand> addParams, string successMsg)
        {
            using var conn = new SqliteConnection(_connStr);
            try
            {
                conn.Open();
                using var cmd = new SqliteCommand(sql, conn);
                addParams?.Invoke(cmd);
                Console.WriteLine(cmd.ExecuteNonQuery() > 0 ? successMsg : "Запись не найдена.");
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
            finally { conn.Close(); }
        }

        private void ExecuteReader(string sql, Action<SqliteCommand> addParams)
        {
            using var conn = new SqliteConnection(_connStr);
            try
            {
                conn.Open();
                using var cmd = new SqliteCommand(sql, conn);
                addParams?.Invoke(cmd);
                using var r = cmd.ExecuteReader();

                Console.WriteLine($"\n{"ID",-4} | {"Название",-22} | {"Автор",-18} | {"Год",-5} | {"Цена",7}");
                Console.WriteLine(new string('-', 66));
                while (r.Read())
                {
                    Console.WriteLine($"{r.GetInt32(0),-4} | {r.GetString(1),-22} | {(r.IsDBNull(2) ? "-" : r.GetString(2)),-18} | {r.GetInt32(3),-5} | {r.GetDouble(4),7:F2}");
                }
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
            finally { conn.Close(); }
        }
    }
}