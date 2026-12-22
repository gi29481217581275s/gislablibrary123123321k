# Отчёт по лабораторной работе № 8

## 1. Цель
REST броней: создать, прочитать, отдельно назначить, отдельно сменить статус. Ответы 201 / 400 / 404 / 409. Ошибки на сервере логируются без stack trace клиенту.

## 2. Что сделали
- Модель `Booking`, DTO `CreateBookingRequest`, `AssignBookingRequest`, `ChangeStatusRequest`, `BookingResponse`.
- Сервис `BookingService` хранит брони в памяти, генерирует `id` и `number` (`BR-0001`), статус `New`.
- `BookingsController` реализует: `POST /api/bookings`, `GET /api/bookings`, `GET /api/bookings/{id}`, `PATCH .../assignee`, `PATCH .../status`.
- Валидация: title 5–80, resourceId > 0, description 10–500 → 400.
- Несуществующий id → 404.
- `InProgress` без исполнителя → 409.
- Два отдельных PATCH: назначение не меняет статус; статус меняется отдельно.
- Добавлен `ApiExceptionFilter`: при неожиданной ошибке клиент получает безопасный `ProblemDetails` без stack trace; сервер пишет строку лога.
- Экспортирована коллекция Postman в `docs/api-collection/bookings.postman_collection.json`.

## 3. Доказательство успеха
| Что проверяли | Как | Результат |
|---|---|---|
| POST создание | коллекция 01 / Swagger | 201, id=1, number=BR-0001, status=New |
| GET список | GET /api/bookings | 200, массив |
| GET по id | GET /api/bookings/1 | 200 |
| PATCH assignee | PATCH /api/bookings/1/assignee | 200, assigneeUserId=5 |
| PATCH status InProgress | после назначения | 200, статус InProgress |

## 4. Доказательство отказов
| Отказ | Как | Ожидание | Факт |
|---|---|---|---|
| 400 | title = "abc" | 400 | ок |
| 404 | GET /api/bookings/999999 | 404 | ок |
| 409 | PATCH status InProgress без assignee | 409 | ок |

## 5. Безопасный 500 и лог
Временно включено учебное исключение при `resourceId = 9999`. Клиент получил ProblemDetails без stack trace. В логе сервера: `CreateBooking failed; resourceId=9999; error=InvalidOperationException`. После проверки исключение убрано.

## 6. Запуск
```bash
cd backend
dotnet run
```