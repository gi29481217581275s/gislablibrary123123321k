| Поле | Значение |
|---|---|
| Дисциплина | Б1.В.ДЭ.01.02.02 |
| Студент / группа | Петров Егор Васильевич / ТРИС-2-23 |
| Тема | Веб-платформа бронирования книг и рабочих мест в библиотеке |
| Руководитель | Шакиров М.М. |
| Год | 2026/2027 |

## 1. Анализ и требования

Предметная область — бронирование библиотечных ресурсов (книг и рабочих мест) в научной библиотеке. Автоматизация нужна, чтобы заменить переписку в мессенджере и бумажные записи единым учётом броней, статусов и ответственных.

Роли: **читатель** (создаёт и отменяет свою новую бронь), **библиотекарь** (назначает исполнителя, переводит назначенную бронь в работу/закрывает), **заведующий** (сводный доступ). Граница MVP: делаем бронь, назначение, статусы, хранение в PostgreSQL и вход с правами; не делаем физическую выдачу, уведомления, оплату, интеграцию с АБИС, мобильное приложение и отчёты.

Артефакты: [lab-01-requirements.md](lab-01-requirements.md), [project-proposal.md](project-proposal.md), [requirements-matrix.md](requirements-matrix.md).

Три обязательных критерия приёмки:
1. **Создать:** дано — читатель вошёл; когда — заполнил title (5–80), resourceId (>0), description (10–500) и нажал «Создать»; тогда — бронь со статусом `New` и человеческим номером.
2. **Назначить:** дано — библиотекарь вошёл, есть бронь `New`; когда — назначает исполнителя отдельным действием; тогда — `assigneeUserId` сохранён, статус не меняется.
3. **В работу:** дано — назначенный библиотекарь вошёл; когда — переводит свою бронь `New → InProgress`; тогда — статус `InProgress`, чужой получает отказ.

## 2. Проектирование и архитектура

Три узла:
```text
Vue 3 + Vite (:5173) → ASP.NET Core (:5000) → PostgreSQL (:5432)
```
Это архитектура web-ИС семестра: браузер не ходит в БД напрямую, все проверки полей, прав и статусов выполняются на сервере.

ER-модель: `roles`, `booking_statuses` (справочники), `users`, `resources` (справочник), `bookings` (главный объект). В `bookings` хранится `resource_id` (FK), а не текст названия ресурса (3НФ). Роль пользователя и статус брони вынесены в справочники `roles` и `booking_statuses` и связаны FK. Назначение (`assignee_user_id`) отделено от статуса.

Черновик REST: `GET /api/bookings`, `GET /api/bookings/{id}`, `POST /api/bookings`, `PATCH /api/bookings/{id}/assignee`, `PATCH /api/bookings/{id}/status`.

Артефакты: [architecture.md](architecture.md), [data-model.md](data-model.md), [api-contract.md](api-contract.md).

## 3. Клиентская часть (UI)

Стек: Vue 3 + Vite, JavaScript (не TypeScript), `vue-router`. Три экрана: `/` (список броней), `/new` (создание), `/login` (вход). Компоненты: `AppHeader.vue`, `BookingTable.vue`; общий массив/состояние — `bookingsStore.js`; API-клиент — `src/api/bookings.js`, `src/api/auth.js`.

Клиентская проверка полей: `title` 5–80 после `trim()`, `resourceId` — целое > 0 (`.number`), `description` 10–500. Запросы через `fetch` с `Authorization: Bearer <JWT>`; состояния списка: загрузка / пусто / данные / ошибка. Пользовательский текст выводится через `{{ }}` (без `v-html`). Семантика: `main`, `form`, `label`, `table`.

Артефакты: каталог `frontend/src/`, отчёты `docs/reports/lab-03.md`…`lab-12.md`.

## 4. Сервер и программный интерфейс (API)

Тонкие контроллеры (`BookingsController`, `AuthController`), DTO (`CreateBookingRequest`, `AssignBookingRequest`, `ChangeStatusRequest`, `BookingResponse`), бизнес-логика в `BookingService` через DI. Коды: `200 / 201 / 400 / 404 / 409`, плюс `401 / 403`. Два раздельных `PATCH`: `/assignee` и `/status`. При неожиданной ошибке клиент получает безопасный `ProblemDetails` (без stack trace), сервер пишет строку лога.

Артефакты: каталог `backend/`, коллекция `docs/api-collection/bookings.postman_collection.json`, отчёт `docs/reports/lab-08.md`.

## 5. База данных

PostgreSQL, учебная БД `course_library`. Таблицы `users`, `resources`, `bookings`, а также справочники `roles` и `booking_statuses`; 3НФ за счёт вынесенных справочников; FK на роли/статусы/ресурсы/пользователей; `CHECK` на длины `title`/`description`; индексы `bookings_status_idx`, `bookings_resource_id_idx`, `bookings_assignee_user_id_idx`. Доступ через EF Core, миграции в Git (`backend/Migrations/`).

Строка подключения хранится в user-secrets (`ConnectionStrings:Default`), в Git отсутствует; в репозитории есть `backend/appsettings.Development.example.json` с плейсхолдерами. `db/schema.sql` и `db/seed.sql` синхронизированы с EF (включая `password_hash` и справочники), поэтому базу можно поднять как миграциями, так и SQL-скриптами. После перезапуска API запись сохраняется в БД (рестарт-тест выполнен).

Артефакты: `db/schema.sql`, `db/seed.sql`, `db/queries.sql`, `backend/Migrations/`, отчёты `lab-09.md`, `lab-10.md`.

## 6. Безопасность и тестирование

Аутентификация — JWT Bearer (`POST /api/auth/login`), авторизация по ролям (`Reader`, `Librarian`, `Manager`) и владельцу брони. Без входа — `401`; чужая роль/чужая бронь — `403`. Пароли хранятся в виде hash (`PasswordHasher<User>`). Матрица ролей: [role-matrix.md](role-matrix.md). XSS: описание с `<script>alert(1)</script>` выводится текстом, alert не выполняется.

Позитив и негатив трёх критериев проверены запросами и через UI (см. [acceptance-check.md](acceptance-check.md), [predefense-check.md](predefense-check.md)).

Артефакты: `docs/role-matrix.md`, отчёт `lab-11.md`, `.gitignore`.

## 7. Поставка и вывод

Поставка — локальный контур по корневому `README.md`: создание БД, user-secrets, миграции EF, запуск backend (:5000) и frontend (:5173), учебные учётки, проверочный сценарий.

Выполнены требования MVP: создание брони, назначение исполнителя, смена статусов, сохранение в PostgreSQL, вход и разграничение прав, безопасный вывод текста. Известные ограничения перечислены в [known-defects.md](known-defects.md).

Запас под ВКР: история броней и время подтверждения; интеграция с АБИС (ИРБИС); очередь ожидания на занятый ресурс; аналитика загрузки мест и популярности книг.

Коммит/состояние демо: ветка `main`, коммит ЛР13.

## Приложение А. Таблица трассировки

| Критерий ЛР1 | Где в UI | Запрос API | Где в БД |
|---|---|---|---|
| 1. Создать | `/new` | `POST /api/bookings` | `bookings` (`status='New'`) |
| 2. Назначить | `/` → «Назначить» | `PATCH /api/bookings/{id}/assignee` | `bookings.assignee_user_id` |
| 3. В работу | `/` → «В работу» | `PATCH /api/bookings/{id}/status` | `bookings.status='InProgress'` |

## Приложение Б. Словарь своей темы

- Главный объект и путь API: бронь (`Booking`), `/api/bookings`
- Справочник и поле-ссылка: ресурс библиотеки (`Resource`), `resourceId`
- Кто создаёт: читатель
- Кого назначают: библиотекарь
- Кто смотрит сводку: заведующий библиотекой
- Статусы: `New`, `InProgress`, `Closed`, `Cancelled`
- Поля: `title`, `description`, `id`, `number`