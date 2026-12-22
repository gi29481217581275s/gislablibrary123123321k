# Отчёт по лабораторной работе № 7

## 1. Цель
Каркас ASP.NET Core Web API на порту 5000: Swagger, /health, /info. Сосед поднимает по README. /health — только доступность процесса, не создание броней.

## 2. Что сделали
- Создан проект `backend/` (`dotnet new webapi -o backend --use-controllers`).
- HTTP-порт зафиксирован 5000 в `backend/Properties/launchSettings.json`.
- Подключены контроллеры и Swagger (Development).
- Добавлены `/health` и `/info` (Minimal API, только liveness/инфо).
- Созданы папки `Controllers/`, `Services/`, `Models/`, `Data/`.
- Сервис `IBookingService`/`BookingService` зарегистрирован через DI (`AddSingleton`); контроллер `BookingsController` получает его через конструктор, а не через `new`.
- В корневой `.gitignore` исключены `**/bin/`, `**/obj/`.

## 3. Доказательство успеха
| Что проверяли | Как | Результат |
|---|---|---|
| Swagger | браузер `/swagger` | ок, список endpoints |
| /health | браузер `/health` | ок, `{"status":"Healthy"}` |
| /info | браузер `/info` | ок, application/environment/version |
| DI | `/api/bookings/status` | ок, сервис внедрён |

## 4. Ограничение /health
Успешный `/health` означает только, что процесс запущен и маршрут отвечает. Он не доказывает работу `POST /api/bookings` — создание брони появится в ЛР8.

## 5. Запуск
```bash
cd backend
dotnet restore
dotnet run