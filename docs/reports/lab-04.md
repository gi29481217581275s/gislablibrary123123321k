# ЛР4. Vue: компоненты и маршруты

## Цель

Разрезать каркас на компоненты и страницы, подключить vue-router: адреса /, /new, /login; таблица получает данные через props, массив в одном bookingsStore.js.

## Что сделано

* Установлен vue-router, подключён в `frontend/src/main.js`.
* Создан `frontend/src/router.js` с тремя маршрутами: `/`, `/new`, `/login`.
* `App.vue` содержит `AppHeader` снаружи и `router-view` внутри.
* Вынесены компоненты `AppHeader.vue`, `BookingTable.vue`.
* Вынесены страницы `BookingList.vue`, `BookingNew.vue`, `Login.vue`.
* Общий массив броней хранится в `frontend/src/bookingsStore.js`.
* Таблица получает массив через props (`:items="items"`), копий массива нет.

Таблица получает массив через props, источник — `bookingsStore.js`.

## Доказательство

* `/` открывает список (ручной ввод URL).
* `/new` открывает форму создания, F5 не даёт белый экран.
* `/login` открывает вход.

