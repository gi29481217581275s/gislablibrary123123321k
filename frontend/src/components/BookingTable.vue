<script setup>
import { reactive } from 'vue'

const STATUS_LABELS = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Закрыта',
  Cancelled: 'Отменена'
}

const props = defineProps({
  items: {
    type: Array,
    required: true
  },
  currentUser: {
    type: Object,
    default: null
  }
})

const emit = defineEmits(['assign', 'change-status'])

const assigneeDraft = reactive({})

function onAssign(itemId) {
  const value = Number(assigneeDraft[itemId] ?? 4)
  emit('assign', itemId, value)
}

function onChangeStatus(itemId, status) {
  emit('change-status', itemId, status)
}
</script>

<template>
  <table>
    <thead>
      <tr>
        <th>ID</th>
        <th>Номер</th>
        <th>Тема</th>
        <th>Ресурс</th>
        <th>Описание</th>
        <th>Статус</th>
        <th>Исполнитель</th>
        <th>Действия</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.id }}</td>
        <td>{{ item.number }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.resourceId }}</td>
        <td>{{ item.description }}</td>
        <td>{{ STATUS_LABELS[item.status] || item.status }}</td>
        <td>{{ item.assigneeUserId ?? '—' }}</td>
        <td class="actions">
          <!-- Библиотекарь: назначение исполнителя -->
          <template v-if="currentUser?.role === 'Librarian'">
            <input
              type="number"
              min="1"
              class="assign-input"
              placeholder="ID исп. (4)"
              v-model.number="assigneeDraft[item.id]"
            >
            <button type="button" @click="onAssign(item.id)">Назначить</button>

            <button
              v-if="item.assigneeUserId === currentUser.id && item.status === 'New'"
              type="button"
              @click="onChangeStatus(item.id, 'InProgress')"
            >
              В работу
            </button>

            <button
              v-if="item.assigneeUserId === currentUser.id && item.status === 'InProgress'"
              type="button"
              @click="onChangeStatus(item.id, 'Closed')"
            >
              Закрыть
            </button>
          </template>

          <!-- Читатель: отмена своей новой брони -->
          <template v-else-if="currentUser?.role === 'Reader'">
            <button
              v-if="item.createdByUserId === currentUser.id && item.status === 'New'"
              type="button"
              @click="onChangeStatus(item.id, 'Cancelled')"
            >
              Отменить
            </button>
          </template>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
table { border-collapse: collapse; width: 100%; font-size: 0.9rem; }
th, td { border: 1px solid #ddd; padding: 6px 8px; text-align: left; vertical-align: top; }
th { background: #f5f5f5; }
.actions { display: flex; flex-wrap: wrap; gap: 4px; align-items: center; }
.assign-input { width: 70px; padding: 2px 4px; }
.actions button { padding: 3px 8px; cursor: pointer; }
</style>