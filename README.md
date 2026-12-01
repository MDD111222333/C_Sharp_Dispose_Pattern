# C_Sharp_Dispose_Pattern

## C#_Dispose_Pattern

### Задание «Контрольная точка №43 — паттерн Dispose, IAsyncDisposable»

Вариант 1. Соединение с БД (имитация)
1. Класс `DatabaseConnection : IDisposable, IAsyncDisposable` с управляемым ресурсом (`List<string>` лог запросов) и нативным ресурсом (`int connectionId`).
2. `protected virtual void Dispose(bool disposing)` — управляемые при `disposing == true`, `connectionId` всегда.
3. Публичный `Dispose()` с `GC.SuppressFinalize(this)`.
4. Финализатор, вызывающий `Dispose(false)`.
5. `DisposeAsync()` через `DisposeAsyncCore()` — имитирует асинхронное закрытие (`await Task.Delay(10)`).
6. Продемонстрируйте оба сценария: `using (new DatabaseConnection())` и `await using (new DatabaseConnection())`.

---

### Результаты и проверочные ключи:

<img width="1260" height="459" alt="изображение" src="https://github.com/user-attachments/assets/fab97270-52f4-40b5-8127-6ab64bf71d17" />


### Результат работы программы:
<img width="1386" height="342" alt="изображение" src="https://github.com/user-attachments/assets/d17d875f-e14a-494e-8ba2-17be0ccb3426" />

