<script setup>
import { ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { getAuthUser, clearAuth } from '../api/auth.js'

const route = useRoute()
const router = useRouter()
const user = ref(getAuthUser())

watch(
  () => route.fullPath,
  () => {
    user.value = getAuthUser()
  }
)

function onLogout() {
  clearAuth()
  user.value = null
  router.push('/login')
}
</script>

<template>
  <header class="app-header">
    <h1>Бронирование библиотечных ресурсов</h1>
    <nav class="app-nav">
      <router-link to="/">Мои брони</router-link>
      <router-link to="/new">Создать бронь</router-link>
      <router-link to="/login">Вход</router-link>
    </nav>
    <div v-if="user" class="user-bar">
      <span>Вы: <strong>{{ user.login }}</strong> ({{ user.role }}, id={{ user.id }})</span>
      <button type="button" @click="onLogout">Выйти</button>
    </div>
  </header>
</template>

<style scoped>
.app-header h1 { font-size: 1.4rem; margin: 0 0 12px; }
.app-nav { display: flex; gap: 12px; margin-bottom: 8px; }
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
.user-bar {
  display: flex;
  align-items: center;
  gap: 12px;
  font-size: 0.9rem;
  margin-bottom: 12px;
  padding: 6px 10px;
  background: #f5f7fb;
  border-radius: 4px;
}
.user-bar button {
  padding: 4px 10px;
  cursor: pointer;
}
</style>