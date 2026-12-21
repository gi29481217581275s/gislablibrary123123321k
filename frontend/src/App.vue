<script setup>
import { ref } from 'vue'

const screen = ref('list')

const items = [
  { id: 1, number: 'BR-0001', title: 'Бронь на среду', resourceId: 12, status: 'New' },
  { id: 2, number: 'BR-0002', title: 'Учебник по алгоритмам', resourceId: 7, status: 'InProgress' }
]
</script>

<template>
  <main class="app">
    <header class="app-header">
      <h1>Бронирование библиотечных ресурсов</h1>
      <nav class="app-nav">
        <button type="button" :class="{ active: screen === 'list' }" @click="screen = 'list'">Мои брони</button>
        <button type="button" :class="{ active: screen === 'new' }" @click="screen = 'new'">Создать бронь</button>
        <button type="button" :class="{ active: screen === 'login' }" @click="screen = 'login'">Вход</button>
      </nav>
    </header>

    <section v-if="screen === 'list'" class="screen">
      <h2>Мои брони</h2>
      <table>
        <thead>
          <tr>
            <th>Номер</th>
            <th>Тема</th>
            <th>Ресурс</th>
            <th>Статус</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in items" :key="item.id">
            <td>{{ item.number }}</td>
            <td>{{ item.title }}</td>
            <td>{{ item.resourceId }}</td>
            <td>{{ item.status }}</td>
          </tr>
        </tbody>
      </table>
    </section>

    <section v-else-if="screen === 'new'" class="screen">
      <h2>Создать бронь</h2>
      <form @submit.prevent class="form">
        <label for="title">Заголовок (5–80 символов)</label>
        <input id="title" name="title" type="text" autofocus>

        <label for="resourceId">Номер ресурса</label>
        <input id="resourceId" name="resourceId" type="number" min="1">

        <label for="description">Описание (10–500 символов)</label>
        <textarea id="description" name="description" rows="4"></textarea>

        <button type="submit">Создать</button>
      </form>
    </section>

    <section v-else-if="screen === 'login'" class="screen">
      <h2>Вход</h2>
      <form @submit.prevent class="form">
        <label for="login">Логин</label>
        <input id="login" name="login" type="text" autocomplete="username">

        <label for="password">Пароль</label>
        <input id="password" name="password" type="password" autocomplete="current-password">

        <button type="submit">Войти</button>
      </form>
    </section>
  </main>
</template>

<style scoped>
.app { max-width: 800px; margin: 0 auto; padding: 16px; font-family: system-ui, sans-serif; }
.app-header h1 { font-size: 1.4rem; margin: 0 0 12px; }
.app-nav { display: flex; gap: 8px; margin-bottom: 16px; }
.app-nav button { padding: 6px 12px; border: 1px solid #ccc; background: #fff; cursor: pointer; border-radius: 4px; }
.app-nav button.active { background: #e8f0ff; border-color: #4a7bd0; }
.screen h2 { font-size: 1.1rem; }
table { border-collapse: collapse; width: 100%; }
th, td { border: 1px solid #ddd; padding: 6px 8px; text-align: left; }
th { background: #f5f5f5; }
.form { display: flex; flex-direction: column; gap: 6px; max-width: 420px; }
.form label { font-weight: 600; margin-top: 8px; }
.form input, .form textarea { padding: 6px 8px; border: 1px solid #bbb; border-radius: 4px; font: inherit; }
.form button { margin-top: 12px; padding: 8px 14px; border: 1px solid #4a7bd0; background: #4a7bd0; color: #fff; border-radius: 4px; cursor: pointer; align-self: flex-start; }
</style>