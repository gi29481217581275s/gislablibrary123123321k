<script setup>
import { ref, onMounted } from 'vue'
import { items, setItems } from '../bookingsStore.js'
import { getBookings, assignBooking, changeBookingStatus } from '../api/bookings.js'
import { getAuthUser } from '../api/auth.js'
import BookingTable from '../components/BookingTable.vue'

const screen = ref('loading') // 'loading' | 'empty' | 'data' | 'error'
const errorMessage = ref('')
const actionMessage = ref('')
const currentUser = ref(getAuthUser())

function describeError(err) {
  if (err.kind === 'network') return 'Нет связи с сервером'
  if (err.status === 401) return 'Требуется вход'
  if (err.status === 403) return 'Нет доступа'
  if (err.status === 409) return 'Действие противоречит состоянию брони'
  if (err.status === 400) return 'Проверьте параметры действия'
  return 'Ошибка выполнения действия'
}

async function loadBookings() {
  screen.value = 'loading'
  errorMessage.value = ''
  actionMessage.value = ''
  currentUser.value = getAuthUser()

  try {
    const list = await getBookings()
    setItems(list)

    if (list.length === 0) {
      screen.value = 'empty'
    } else {
      screen.value = 'data'
    }
  } catch (err) {
    errorMessage.value = describeError(err)
    screen.value = 'error'
  }
}

async function onAssign(bookingId, assigneeUserId) {
  actionMessage.value = ''
  try {
    await assignBooking(bookingId, assigneeUserId)
    await loadBookings()
  } catch (err) {
    actionMessage.value = describeError(err)
  }
}

async function onChangeStatus(bookingId, status) {
  actionMessage.value = ''
  try {
    await changeBookingStatus(bookingId, status)
    await loadBookings()
  } catch (err) {
    actionMessage.value = describeError(err)
  }
}

onMounted(loadBookings)
</script>

<template>
  <section class="screen">
    <h2>Мои брони</h2>

    <p v-if="actionMessage" class="state error" role="alert">{{ actionMessage }}</p>

    <p v-if="screen === 'loading'" class="state">Загрузка…</p>

    <p v-else-if="screen === 'empty'" class="state">Записей пока нет</p>

    <div v-else-if="screen === 'data'">
      <BookingTable
        :items="items"
        :current-user="currentUser"
        @assign="onAssign"
        @change-status="onChangeStatus"
      />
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