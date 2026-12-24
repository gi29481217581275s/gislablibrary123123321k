# Матрица ролей

Выбор аутентификации: **JWT Bearer** (токен в заголовке Authorization).

## Учебные учётки

|Логин|Роль|Пароль (учебный)|
|-|-|-|
|reader1|Reader (читатель)|Passw0rd!|
|librarian1|Librarian (библиотекарь)|Passw0rd!|
|librarian2|Librarian (библиотекарь)|Passw0rd!|
|manager1|Manager (заведующий)|Passw0rd!|

Пароли в PostgreSQL хранятся как hash (PasswordHasher), не открытым текстом.

## Матрица «роль × действие»

|Действие|Reader|Librarian|Manager|Гость|
|-|-|-|-|-|
|POST /api/bookings (создать)|да → 201|нет → 403|нет → 403|нет → 401|
|PATCH /api/bookings/{id}/assignee|нет → 403|да → 200|нет → 403|нет → 401|
|PATCH /api/bookings/{id}/status (своя/назначенная)|только отмена своей New → Cancelled|да, если он assignee|нет → 403|нет → 401|
|PATCH /api/bookings/{id}/status (чужая)|нет → 403|нет → 403|нет → 403|нет → 401|
|GET /api/bookings|да|да|да|нет → 401|



