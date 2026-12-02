using System;

namespace BookLibrary
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string connStr = "Data Source=library.db";

            Database.Initialize(connStr);
            var books = new Book(connStr);

            while (true)
            {
                Console.WriteLine("                          <<<<БИБЛИОТЕКА>>>>");
                Console.WriteLine("1.Добавить  2.Все книги  3.Поиск по автору  4.Цена  5.Удалить  6.Отчёт  0.Выход> ");
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Название: "); string t = Console.ReadLine();
                        Console.Write("Автор: "); string a = Console.ReadLine();
                        Console.Write("Год: "); int.TryParse(Console.ReadLine(), out int y);
                        Console.Write("Цена: "); double.TryParse(Console.ReadLine(), out double p);
                        books.AddBook(t, a, y, p);
                        break;
                    case "2": books.ShowAllBooks(); break;
                    case "3":
                        Console.Write("Автор: ");
                        books.FindByAuthor(Console.ReadLine());
                        break;
                    case "4":
                        Console.Write("ID: "); int.TryParse(Console.ReadLine(), out int uId);
                        Console.Write("Новая цена: "); double.TryParse(Console.ReadLine(), out double np);
                        books.UpdatePrice(uId, np);
                        break;
                    case "5":
                        Console.Write("ID: "); int.TryParse(Console.ReadLine(), out int dId);
                        books.DeleteBook(dId);
                        break;
                    case "6":
                        Console.Write("Мин. цена: "); double.TryParse(Console.ReadLine(), out double min);
                        Console.Write("Макс. цена: "); double.TryParse(Console.ReadLine(), out double max);
                        books.ShowBooksByPriceRange(min, max);
                        break;
                    case "0": return;
                }
            }
        }
    }
}