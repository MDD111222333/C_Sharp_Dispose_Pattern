using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dispose_Pattern_Demo
{
    public class DatabaseConnection : IDisposable, IAsyncDisposable
    {
        private bool disposed = false;
        private List<string> queryLog = new List<string> { "SELECT * FROM Users", "INSERT INTO Logs VALUES (...)" };
        private int connectionId = 1042;

        public DatabaseConnection()
        {
            Console.WriteLine($"[Соединение #{connectionId}] Открыто.");
        }

        public void ExecuteQuery(string query)
        {
            if (disposed) throw new ObjectDisposedException(nameof(DatabaseConnection));
            queryLog.Add(query);
            Console.WriteLine($"Выполнен запрос: {query}");
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public async ValueTask DisposeAsync()
        {
            await DisposeAsyncCore();
            Dispose(false);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    if (queryLog != null)
                    {
                        queryLog.Clear();
                        Console.WriteLine($"[Синхронная очистка] Управляемый ресурс (лог запросов) очищен.");
                    }
                }

                connectionId = 0;
                Console.WriteLine($"[Очистка хэндла] Нативный ресурс (connectionId) сброшен.");

                disposed = true;
            }
        }

        protected virtual async ValueTask DisposeAsyncCore()
        {
            await Task.Delay(10);
            if (queryLog != null)
            {
                queryLog.Clear();
                Console.WriteLine($"[Асинхронная очистка] DisposeAsyncCore выполнен: лог сброшен асинхронно.");
            }
        }

        ~DatabaseConnection()
        {
            Dispose(false);
            Console.WriteLine($"[Финализатор] Вызван для соединения.");
        }
    }
}