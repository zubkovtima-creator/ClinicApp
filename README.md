# 🏥 ClinicApp - Стоматологічна клініка

[![.NET](https://img.shields.io/badge/.NET-10.0-blue)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-purple)](https://learn.microsoft.com/dotnet/csharp/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-green)](https://asp.net/)
[![Entity Framework](https://img.shields.io/badge/Entity%20Framework-8.0-orange)](https://learn.microsoft.com/ef/)
[![License](https://img.shields.io/badge/License-MIT-yellow)](LICENSE)

## Про проект

**ClinicApp** — це веб-додаток для управління стоматологічною клінікою. Розроблено на ASP.NET Core MVC з використанням Entity Framework Core.

## Функціональні можливості

- Додавання лікарів (ПІБ, телефон, спеціалізація)
- Редагування інформації про лікарів
- Видалення лікарів
- Запис пацієнтів на прийом
- Перевірка зайнятості слотів
- Перенесення записів
- Скасування записів

## Технології

| Компонент | Технологія |
|-----------|------------|
| Бекенд | .NET 10.0, ASP.NET Core MVC |
| Мова | C# 12.0 |
| ORM | Entity Framework Core 8.0 |
| База даних | SQL Server (LocalDB) |
| Фронтенд | HTML, CSS, Bootstrap 5 |
| Архітектура | N-Layer (MVC) |

## Швидкий старт

### Вимоги

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) або VS Code
- [SQL Server LocalDB](https://docs.microsoft.com/sql/database-engine/configure-windows/sql-server-localdb)

### Запуск

```bash
cd ClinicApp
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run --urls="https://localhost:5001"

Відкрийте браузер: https://localhost:5001

Структура проекту

ClinicApp/
├── Controllers/
│   ├── DoctorsController.cs
│   └── AppointmentsController.cs
├── Data/
│   └── AppDbContext.cs
├── Models/
│   ├── Doctor.cs
│   └── Appointment.cs
├── Services/
│   ├── IDoctorService.cs
│   ├── DoctorService.cs
│   ├── IAppointmentService.cs
│   └── AppointmentService.cs
├── Views/
│   ├── Doctors/
│   └── Appointments/
├── Program.cs
└── appsettings.json

Автор
zubkovtima-creator

GitHub: https://github.com/zubkovtima-creator

Зроблено з ❤️ на .NET Core

