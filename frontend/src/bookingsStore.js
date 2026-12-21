import { ref } from 'vue'

export const items = ref([
  { id: 1, number: 'BR-0001', title: 'Бронь на среду', resourceId: 12, status: 'New' },
  { id: 2, number: 'BR-0002', title: 'Учебник по алгоритмам', resourceId: 7, status: 'InProgress' }
])