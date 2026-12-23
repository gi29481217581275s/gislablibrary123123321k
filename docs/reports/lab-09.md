# Отчёт по лабораторной работе № 9

## 1. Цель
Схема PostgreSQL под проект «брони библиотечных ресурсов»: таблицы со связями, четыре статуса, учебные данные и запросы с фильтром, сортировкой, JOIN и GROUP BY.

## 2. Что сделали
- Созданы файлы `db/schema.sql`, `db/seed.sql`, `db/queries.sql`.
- Таблицы: `users`, `resources` (справочник), `bookings` (главный объект).
- В `bookings`: PK, FK на `resources` и `users`, `CHECK` на 4 статуса (`New`, `InProgress`, `Closed`, `Cancelled`), `CHECK` на длины `title`/`description`.
- Индексы: `bookings_status_idx`, `bookings_resource_id_idx`, `bookings_assignee_user_id_idx`.
- `seed.sql`: 4 пользователя (читатель, библиотекарь, заведующий), 4 ресурса, 4 брони со всеми статусами.
- `queries.sql`: фильтр+сортировка, JOIN с ресурсами, JOIN с пользователями, GROUP BY по статусам.
- Повторный запуск `schema.sql` безопасен (DROP ... CASCADE).

## 3. Доказательство успеха
| Что проверяли | Как | Результат |
|---|---|---|
| Фильтр и сортировка | запрос 1 | ок, BR-0001 (New) |
| JOIN с ресурсами | запрос 2 | ок, видно name ресурса |
| JOIN с пользователями | запрос 3 | ок, created_by и assignee |
| GROUP BY | запрос 4 | ок, 4 группы по 1 |

## 4. Доказательство ограничения CHECK
| Что сделали неверно | Ожидание | Факт |
|---|---|---|
| INSERT со status = 'Done' | отказ CHECK constraint | ок: ERROR: violates check constraint "bookings_status_check" |

## 5. Запуск
```bash
psql -U postgres -d course_library -f db/schema.sql
psql -U postgres -d course_library -f db/seed.sql
psql -U postgres -d course_library -f db/queries.sql
```