using System;
using System.Threading.Tasks;

namespace Dispose_Pattern_Demo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("=== Контрольная точка №43 — паттерн Dispose, IAsyncDisposable ===");
                    Console.WriteLine("1. Демонстрация синхронного using");
                    Console.WriteLine("2. Демонстрация асинхронного await using");
                    Console.WriteLine("3. Выход");
                    Console.Write("Выберите действие: ");
                    string? choice = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(choice) || choice.Trim().ToLower() == "stop" || choice == "3")
                    {
                        break;
                    }

                    if (choice == "1")
                    {
                        Console.WriteLine("\n--- Начало синхронного блока using ---");
                        using (DatabaseConnection db = new DatabaseConnection())
                        {
                            db.ExecuteQuery("SELECT * FROM Orders");
                        }
                        Console.WriteLine("--- Конец синхронного блока using ---\n");
                    }
                    else if (choice == "2")
                    {
                        Console.WriteLine("\n--- Начало асинхронного блока await using ---");
                        await using (DatabaseConnection dbAsync = new DatabaseConnection())
                        {
                            dbAsync.ExecuteQuery("UPDATE Settings SET Value = 1");
                        }
                        Console.WriteLine("--- Конец асинхронного блока await using ---\n");
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор. Попробуйте снова.\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
    }
}