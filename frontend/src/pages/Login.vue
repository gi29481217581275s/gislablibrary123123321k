<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login as loginApi, saveAuth } from '../api/auth.js'

const router = useRouter()

const loginValue = ref('')
const password = ref('')
const isSubmitting = ref(false)
const errorMessage = ref('')

async function onLogin() {
  if (isSubmitting.value) return

  errorMessage.value = ''
  const loginTrim = loginValue.value.trim()

  if (!loginTrim || !password.value) {
    errorMessage.value = 'Введите логин и пароль'
    return
  }

  isSubmitting.value = true

  try {
    const data = await loginApi(loginTrim, password.value)
    saveAuth(data)
    router.push('/')
  } catch (err) {
    if (err.status === 401) {
      errorMessage.value = 'Неверный логин или пароль'
    } else if (err.status === 400) {
      errorMessage.value = 'Проверьте поля'
    } else {
      errorMessage.value = 'Нет связи с сервером'
    }
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section class="screen">
    <h2>Вход</h2>
    <form @submit.prevent="onLogin" class="form" novalidate>
      <label for="login">Логин</label>
      <input
        id="login"
        name="login"
        type="text"
        v-model="loginValue"
        autocomplete="username"
        autofocus
      >

      <label for="password">Пароль</label>
      <input
        id="password"
        name="password"
        type="password"
        v-model="password"
        autocomplete="current-password"
      >

      <p v-if="errorMessage" class="error" role="alert">{{ errorMessage }}</p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Входим…' : 'Войти' }}
      </button>
    </form>
  </section>
</template>

<style scoped>
.screen h2 { font-size: 1.1rem; }
.form { display: flex; flex-direction: column; gap: 6px; max-width: 420px; }
.form label { font-weight: 600; margin-top: 8px; }
.form input { padding: 6px 8px; border: 1px solid #bbb; border-radius: 4px; font: inherit; }
.form button { margin-top: 12px; padding: 8px 14px; border: 1px solid #4a7bd0; background: #4a7bd0; color: #fff; border-radius: 4px; cursor: pointer; align-self: flex-start; }
.form button:disabled { opacity: 0.6; cursor: not-allowed; }
.error { color: #b00020; margin: 0; font-size: 0.9rem; }
</style>