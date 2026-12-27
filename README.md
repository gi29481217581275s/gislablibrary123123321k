# Веб-платформа бронирования книг и рабочих мест в библиотеке

**ФИО:** Петров Егор Васильевич  
**Группа:** ТРИС-2-23
**Стек:** Vue 3 + ASP.NET Core + PostgreSQL  
**Статус темы:** утверждено

## О теме

Система для бронирования библиотечных ресурсов (книг и рабочих мест).
Главный объект - бронь. Читатель создаёт бронь, библиотекарь назначает
ответственного и подтверждает выдачу, заведующий смотрит сводку.

## Документация

* [Требования](docs/lab-01-requirements.md)
* [Архитектура](docs/architecture.md)
* [Модель данных](docs/data-model.md)
* [API-контракт](docs/api-contract.md)
* [Матрица требований](docs/requirements-matrix.md)
* [Матрица ролей](docs/role-matrix.md)
* [Чек-лист приёмки](docs/acceptance-check.md)
* [Известные ограничения](docs/known-defects.md)
* [Предзащита и дефекты](docs/predefense-check.md)
* [Пояснительная записка](docs/kursovaya-zapiska.md)

## Запуск frontend

Создайте локальный `.env` на основе примера (в Git он не попадает):

```bash
cd frontend
cp .env.example .env
```

В `frontend/.env` должно быть:

```env
VITE_API_BASE_URL=http://localhost:5000
VITE_USE_MOCK=false
```

Затем:

```bash
npm install
npm run dev
```

## Запуск backend (ASP.NET Core Web API)

```bash
cd backend
dotnet restore
dotnet run
```

- REST броней: `/api/bookings` (POST, GET, GET/{id}, PATCH /assignee, PATCH /status)
- DELETE не используется; отмена — `PATCH /status` со значением `Cancelled`.
- Данные пока в памяти, после перезапуска пропадают.
- Коллекция запросов: `docs/api-collection/bookings.postman_collection.json`.

## База данных (PostgreSQL)

Учебная база: `course_library`. Команды из корня репозитория:

```bash
createdb -U postgres course_library
psql -U postgres -d course_library -f db/schema.sql
psql -U postgres -d course_library -f db/seed.sql
psql -U postgres -d course_library -f db/queries.sql
```

Пароль вводится интерактивно и в Git не хранится.

### База данных и миграции (EF Core)

Строка подключения хранится локально в user-secrets:

```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_library;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

Применить миграции:

```bash
cd backend
dotnet ef database update
dotnet run
```

Данные хранятся в PostgreSQL и сохраняются после перезапуска API.
Схема создаётся миграциями EF Core.

## Аутентификация и роли (JWT)

Выбран JWT Bearer. Секрет задаётся локально через user-secrets:

```bash
cd backend
dotnet user-secrets set "Jwt:Key" "ваш-длинный-секрет-не-в-git"
dotnet user-secrets set "Jwt:Issuer" "LibraryBookingApi"
dotnet user-secrets set "Jwt:Audience" "LibraryBookingClient"
```

Вход: POST /api/auth/login с { "login": "...", "password": "..." } → токен.
Токен передаётся в заголовке Authorization: Bearer <token>.

Учебные учётки (пароли в БД хранятся hash):
reader1 / Passw0rd! — Reader
librarian1 / Passw0rd! — Librarian
librarian2 / Passw0rd! — Librarian
manager1 / Passw0rd! — Manager

Проверочный сценарий
Войти reader1 → /new → создать бронь → запомнить id/number.
Войти librarian1 → назначить исполнителя (например, id=4).
Войти librarian2 → «В работу» (InProgress).
Сверить id в UI, Network и SQL; перезапустить API — запись на месте.