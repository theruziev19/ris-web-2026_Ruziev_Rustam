import { ref } from 'vue'

export const notice = ref('')
export const sites = { 2: 'Водозабор', 4: 'Охлаждение', 7: 'Машинный зал' }
export const statuses = {
  New: 'Новая', InProgress: 'В работе', Closed: 'Закрыта', Cancelled: 'Отменена'
}
export const items = ref([])
