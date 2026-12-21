import { ref } from 'vue'

export const items = ref([])

export function setItems(list) {
  items.value = list
}

export function addItem(created) {
  items.value.push(created)
}