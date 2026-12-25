# Отчёт по лабораторной работе № 9

## 1. Цель
Схема PostgreSQL под проект «брони библиотечных ресурсов»: таблицы со связями, четыре статуса, учебные данные и запросы с фильтром, сортировкой, JOIN и GROUP BY.

## 2. Что сделали
- Созданы файлы `db/schema.sql`, `db/seed.sql`, `db/queries.sql`.
- Таблицы: `roles`, `booking_statuses` (справочники), `users`, `resources` (справочник), `bookings` (главный объект).
- Роль пользователя и статус брони вынесены в справочники `roles(code, name)` и `booking_statuses(code, name)`; в `users.role` и `bookings.status` — внешние ключи `REFERENCES roles(code)` и `REFERENCES booking_statuses(code)`.
- В `bookings`: PK, FK на `resources` и `users`, `CHECK` на длины `title`/`description` (5–80 и 10–500), индексы `bookings_status_idx`, `bookings_resource_id_idx`, `bookings_assignee_user_id_idx`.
- В `users` добавлено поле `password_hash` (согласовано с EF-миграцией ЛР11).
- `seed.sql`: 3 роли, 4 статуса, 4 пользователя (с учебным hash), 4 ресурса, 4 брони со всеми статусами.
- `queries.sql`: фильтр+сортировка, JOIN с ресурсами и справочником статусов, JOIN с пользователями/ролями, GROUP BY по статусам.
- Повторный запуск `schema.sql` безопасен (DROP ... CASCADE).

## 3. Доказательство успеха
| Что проверяли | Как | Результат |
|---|---|---|
| Фильтр и сортировка | запрос 1 | ок, BR-0001 (New) |
| JOIN с ресурсами | запрос 2 | ок, видно name ресурса |
| JOIN с пользователями | запрос 3 | ок, created_by и assignee |
| GROUP BY | запрос 4 | ок, 4 группы по 1 |

## 4. Доказательство ограничения FK
| Что сделали неверно | Ожидание | Факт |
|---|---|---|
| INSERT со status = 'Done' | отказ FK на `booking_statuses` | ок: violates foreign key constraint "bookings_status_fkey" |

## 5. Запуск
```bash
psql -U postgres -d course_library -f db/schema.sql
psql -U postgres -d course_library -f db/seed.sql
psql -U postgres -d course_library -f db/queries.sql
```