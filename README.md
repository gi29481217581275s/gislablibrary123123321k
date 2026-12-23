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

## Запуск клиента (Vue)

```bash
cd frontend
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

