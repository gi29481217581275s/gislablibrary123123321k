import { ref } from 'vue'

export const items = ref([
  { id: 1, number: 'BR-0001', title: 'Бронь на среду', resourceId: 12, status: 'New' },
  { id: 2, number: 'BR-0002', title: 'Учебник по алгоритмам', resourceId: 7, status: 'InProgress' }
])

export const nextId = ref(3)

export function addItem({ title, resourceId, description }) {
  const id = nextId.value++
  const number = `BR-${String(id).padStart(4, '0')}`

  items.value.push({
    id,
    number,
    title,
    resourceId,
    description,
    status: 'New'
  })

  return id
}