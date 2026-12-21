<template>
  <header class="app-header">
    <h1>Бронирование библиотечных ресурсов</h1>
    <nav class="app-nav">
      <router-link to="/">Мои брони</router-link>
      <router-link to="/new">Создать бронь</router-link>
      <router-link to="/login">Вход</router-link>
    </nav>
  </header>
</template>

<style scoped>
.app-header h1 { font-size: 1.4rem; margin: 0 0 12px; }
.app-nav { display: flex; gap: 12px; margin-bottom: 16px; }
.app-nav a {
  padding: 6px 12px;
  border: 1px solid #ccc;
  border-radius: 4px;
  text-decoration: none;
  color: #222;
  background: #fff;
}
.app-nav a.router-link-active {
  background: #e8f0ff;
  border-color: #4a7bd0;
  font-weight: 600;
}
</style>