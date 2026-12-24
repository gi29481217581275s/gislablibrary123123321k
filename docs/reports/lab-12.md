# Отчёт по лабораторной работе № 12

## 1. Цель
Развёрнутый стенд Vue + API + Postgres: один номер на экране, в Network и в таблице. Три критерия из ТЗ без ручных правок БД.

## 2. Что сделали
- Frontend переведён на реальный API (`VITE_USE_MOCK=false`, `VITE_API_BASE_URL=http://localhost:5000`).
- В `api/bookings.js` добавлены `assignBooking` и `changeBookingStatus` с JWT-заголовком.
- В `AppHeader.vue` добавлены отображение текущего пользователя (логин, роль, id) и кнопка «Выйти».
- В `BookingTable.vue` / `BookingList.vue` добавлены действия: назначение исполнителя (Librarian), переход New → InProgress → Closed (назначенный Librarian), отмена New → Cancelled (Reader).
- Проверен CORS для `http://localhost:5173` (и `127.0.0.1:5173`), запросы идут на `:5000`.
- Пройден сквозной сценарий с одним `id` в UI, Network, SQL и после рестарта API.
- Оформлены `docs/acceptance-check.md`, `docs/known-defects.md`.

## 3. Доказательство успеха
| Где | Что видно |
|---|---|
| UI | строка с id и number, статус изменён на InProgress |
| Network | POST 201, PATCH assignee 200, PATCH status 200 на `:5000` |
| SQL | `SELECT ... WHERE id = ...` — та же запись |
| После рестарта API | GET возвращает ту же запись |

## 4. Ограничения
См. `docs/known-defects.md`.

## 5. Запуск
```bash
cd backend
dotnet ef database update
dotnet run
```

```bash
cd frontend
npm install
npm run dev
```

Swagger: http://localhost:5000/swagger
UI: http://localhost:5173