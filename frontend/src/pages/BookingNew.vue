<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { createBooking } from '../api/bookings.js'
import { addItem } from '../bookingsStore.js'

const router = useRouter()

const form = ref({
  title: '',
  resourceId: 0,
  description: ''
})

const errors = ref({
  title: '',
  resourceId: '',
  description: ''
})

const isSubmitting = ref(false)
const submitError = ref('')

async function onCreate() {
  if (isSubmitting.value) return

  errors.value = {
    title: '',
    resourceId: '',
    description: ''
  }
  submitError.value = ''

  const title = form.value.title.trim()
  const description = form.value.description.trim()
  const resourceId = form.value.resourceId

  let isValid = true

  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема: от 5 до 80 символов'
    isValid = false
  }

  if (!Number.isInteger(resourceId) || resourceId <= 0) {
    errors.value.resourceId = 'Номер ресурса: целое число больше 0'
    isValid = false
  }

  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
    isValid = false
  }

  if (!isValid) return

  isSubmitting.value = true

  try {
    const created = await createBooking({ title, resourceId, description })

    addItem(created)

    form.value = {
      title: '',
      resourceId: 0,
      description: ''
    }

    router.push('/')
  } catch (err) {
    if (err.kind === 'network') {
      submitError.value = 'Нет связи с сервером'
    } else if (err.status === 401) {
      submitError.value = 'Требуется вход'
    } else if (err.status === 403) {
      submitError.value = 'Нет доступа'
    } else if (err.status === 400) {
      submitError.value = 'Проверьте поля'
    } else if (err.status === 500) {
      submitError.value = 'Сервер не смог обработать запрос'
    } else {
      submitError.value = 'Не удалось создать бронь'
    }
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section class="screen">
    <h2>Создать бронь</h2>

    <form @submit.prevent="onCreate" class="form" novalidate>
      <label for="title">Заголовок (5–80 символов)</label>
      <input
        id="title"
        name="title"
        type="text"
        v-model="form.title"
        autofocus
        aria-describedby="title-error"
      >
      <p v-if="errors.title" id="title-error" class="error" role="alert">
        {{ errors.title }}
      </p>

      <label for="resourceId">Номер ресурса</label>
      <input
        id="resourceId"
        name="resourceId"
        type="number"
        min="1"
        v-model.number="form.resourceId"
        aria-describedby="resourceId-error"
      >
      <p v-if="errors.resourceId" id="resourceId-error" class="error" role="alert">
        {{ errors.resourceId }}
      </p>

      <label for="description">Описание (10–500 символов)</label>
      <textarea
        id="description"
        name="description"
        rows="4"
        v-model="form.description"
        aria-describedby="description-error"
      ></textarea>
      <p v-if="errors.description" id="description-error" class="error" role="alert">
        {{ errors.description }}
      </p>

      <p v-if="submitError" class="error submit-error" role="alert">
        {{ submitError }}
      </p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём…' : 'Создать' }}
      </button>
    </form>
  </section>
</template>

<style scoped>
.screen h2 { font-size: 1.1rem; }
.form { display: flex; flex-direction: column; gap: 6px; max-width: 420px; }
.form label { font-weight: 600; margin-top: 8px; }
.form input, .form textarea { padding: 6px 8px; border: 1px solid #bbb; border-radius: 4px; font: inherit; }
.form button { margin-top: 12px; padding: 8px 14px; border: 1px solid #4a7bd0; background: #4a7bd0; color: #fff; border-radius: 4px; cursor: pointer; align-self: flex-start; }
.form button:disabled { opacity: 0.6; cursor: not-allowed; }
.error { color: #b00020; margin: 0; font-size: 0.9rem; }
.submit-error { margin-top: 8px; }
</style>