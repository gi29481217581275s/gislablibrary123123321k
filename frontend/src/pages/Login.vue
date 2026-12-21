<template>
  <section class="screen">
    <h2>Вход</h2>
    <form @submit.prevent class="form">
      <label for="login">Логин</label>
      <input id="login" name="login" type="text" autocomplete="username">

      <label for="password">Пароль</label>
      <input id="password" name="password" type="password" autocomplete="current-password">

      <button type="submit">Войти</button>
    </form>
  </section>
</template>

<style scoped>
.screen h2 { font-size: 1.1rem; }
.form { display: flex; flex-direction: column; gap: 6px; max-width: 420px; }
.form label { font-weight: 600; margin-top: 8px; }
.form input { padding: 6px 8px; border: 1px solid #bbb; border-radius: 4px; font: inherit; }
.form button { margin-top: 12px; padding: 8px 14px; border: 1px solid #4a7bd0; background: #4a7bd0; color: #fff; border-radius: 4px; cursor: pointer; align-self: flex-start; }
</style>