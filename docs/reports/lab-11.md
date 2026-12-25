# Отчёт по лабораторной работе № 11

## 1. Цель
Вход и права: гость не создаёт (401), пользователь без роли получает 403, библиотекарь не двигает чужую бронь (403), пароль в БД — hash, опасный HTML в описании показывается текстом.

## 2. Что сделали
- Выбран JWT Bearer; секрет `Jwt:Key` в user-secrets.
- Добавлен `PasswordHash` в `User`, маппинг `password_hash`.
- `AuthController`: `POST /api/auth/login`, проверка пароля через `PasswordHasher<User>`, выдача JWT с claims (id, login, role).
- В `Program.cs`: JWT authentication/authorization, CORS для `http://localhost:5173`, сидирование учебных пользователей с хешами и ресурсов.
- `BookingsController`: `[Authorize]`; создание только `Reader`; назначение только `Librarian`; смена статуса с проверкой роли/владельца в сервисе.
- `BookingService`: библиотекарь меняет статус только назначенной ему брони; читатель может только отменить свою новую бронь; иначе 403/409.
- Frontend: `api/auth.js`, `Login.vue` сохраняет токен; `bookings.js` добавляет `Authorization: Bearer`; `BookingTable.vue` выводит описание через `{{ }}`.
- Создана `docs/role-matrix.md`.
- SQL-скрипты `db/schema.sql` и `db/seed.sql` выровнены с EF: в `users` есть `password_hash`, в seed для всех учебных учёток вставлены hash-значения пароля `Passw0rd!`; роли и статусы берутся из справочников `roles` и `booking_statuses` через FK.

## 3. Доказательство успеха
| Что проверяли | Как | Результат |
|---|---|---|
| Вход reader1 | POST /api/auth/login | 200, token |
| Создание читателем | POST /api/bookings с токеном | 201 |
| Назначение библиотекарем | PATCH assignee librarian1 | 200 |
| XSS в описании | UI, `<script>alert(1)</script>` | текст на экране, alert нет |

## 4. Доказательство отказов
| Что сделали неверно | Ожидание | Факт |
|---|---|---|
| POST без токена | 401 | ок |
| Reader → PATCH assignee | 403 | ок |
| librarian1 → статус брони, назначенной librarian2 | 403 | ок |

## 5. Пароль в БД
`SELECT login, password_hash FROM users;` — длинный hash, не `Passw0rd!`.

## 6. Запуск
```bash
cd backend
dotnet ef database update
dotnet run
```