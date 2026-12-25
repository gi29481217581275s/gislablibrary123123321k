# Отчёт по лабораторной работе № 10

## 1. Цель
Сервер через EF Core пишет в PostgreSQL. Создали запись → перезапустили API → запись на месте. Строка подключения не в Git.

## 2. Что сделали
- Установлены пакеты `Microsoft.EntityFrameworkCore.Design`, `Npgsql.EntityFrameworkCore.PostgreSQL`.
- Строка подключения вынесена в user-secrets (`ConnectionStrings:Default`), в `appsettings.json` пароля нет.
- Созданы модели `User`, `Resource`, обновлена `Booking` (добавлен `CreatedAt`).
- Создан `AppDbContext`: маппинг на таблицы `users`, `resources`, `bookings` (snake_case), связи FK, уникальные индексы, CHECK статусов и длин, индексы `status`, `resource_id`, `assignee_user_id`.
- `BookingService` переведён с List в памяти на `AppDbContext` (Scoped).
- Создана и применена миграция `InitialCreate`.
- Проверен рестарт-тест: запись сохраняется после перезапуска API.
- Добавлен `backend/appsettings.Development.example.json` с плейсхолдерами (`Password=CHANGE_ME`, `Jwt:Key=CHANGE_ME...`); реальные секреты остаются в user-secrets.

## 3. Доказательство успеха
| Что проверяли | Как | Результат |
|---|---|---|
| POST создание | Swagger/Postman | 201, id=5, number=BR-0005 |
| GET по id после рестарта | остановить API, запустить, GET /api/bookings/5 | ок, та же запись |
| SQL | SELECT id, number, title, status FROM bookings WHERE id=5 | ок, строка в БД |

## 4. Секреты
Строка подключения в user-secrets, в Git отсутствует. `git grep -i "Password="` — пусто.

## 5. Запуск
```bash
cd backend
dotnet ef database update
dotnet run
```

Swagger: http://localhost:5000/swagger