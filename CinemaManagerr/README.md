# CinemaManager
Настольное приложение для управления кинотеатром (продажа билетов, отчетность).

## Стек
- C# (.NET 8)
- WPF
- Microsoft SQL Server
- ADO.NET (Microsoft.Data.SqlClient)

## Как запустить
1. В SQL Server Management Studio выполните скрипт `database/setup.sql`.
2. Откройте решение `src/CinemaManager/CinemaManager.csproj` в Visual Studio.
3. Проверьте строку подключения в `Data/DbHelper.cs` (должна совпадать с вашим сервером).
4. Запустите проект (F5).

## Автор
[Ваше Имя]