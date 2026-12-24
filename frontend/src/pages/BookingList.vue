<script setup>
import { ref, onMounted } from 'vue'
import { items, setItems } from '../bookingsStore.js'
import { getBookings } from '../api/bookings.js'
import BookingTable from '../components/BookingTable.vue'

const screen = ref('loading') // 'loading' | 'empty' | 'data' | 'error'
const errorMessage = ref('')

async function loadBookings() {
  screen.value = 'loading'
  errorMessage.value = ''

  try {
    const list = await getBookings()
    setItems(list)

    if (list.length === 0) {
      screen.value = 'empty'
    } else {
      screen.value = 'data'
    }
  } catch (err) {
    if (err.kind === 'network') {
      errorMessage.value = 'Нет связи с сервером'
    } else if (err.status === 401) {
      errorMessage.value = 'Требуется вход'
    } else if (err.status === 403) {
      errorMessage.value = 'Нет доступа'
    } else {
      errorMessage.value = 'Не удалось загрузить список броней'
    }
    screen.value = 'error'
  }
}

onMounted(loadBookings)
</script>

<template>
  <section class="screen">
    <h2>Мои брони</h2>

    <p v-if="screen === 'loading'" class="state">Загрузка…</p>

    <p v-else-if="screen === 'empty'" class="state">Записей пока нет</p>

    <div v-else-if="screen === 'data'">
      <BookingTable :items="items" />
    </div>

    <div v-else-if="screen === 'error'" class="state error" role="alert">
      <p>{{ errorMessage }}</p>
      <button type="button" @click="loadBookings">Повторить</button>
    </div>
  </section>
</template>

<style scoped>
.screen h2 { font-size: 1.1rem; }
.state { margin: 12px 0; }
.error { color: #b00020; }
.error button { margin-top: 8px; padding: 6px 12px; cursor: pointer; }
</style>