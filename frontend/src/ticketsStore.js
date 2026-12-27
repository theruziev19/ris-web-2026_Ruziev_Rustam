import { ref } from 'vue'

export const notice = ref('')
export const sites = { 2: 'Водозабор', 4: 'Охлаждение', 7: 'Машинный зал' }
export const statuses = {
  New: 'Новая', InProgress: 'В работе', Closed: 'Закрыта', Cancelled: 'Отменена'
}
let nextNumber = 105
export const items = ref([
  { id: 42, number: 'НР-0104', title: 'Вибрация насоса Н-4', siteId: 7, status: 'New',
    description: 'При пуске слышен стук со стороны привода.' },
  { id: 41, number: 'НР-0103', title: 'Течь торцевого уплотнения Н-2', siteId: 2, status: 'InProgress',
    description: 'После запуска под валом собирается вода.' },
  { id: 40, number: 'НР-0102', title: 'Перегрев подшипника Н-8', siteId: 4, status: 'InProgress',
    description: 'Корпус нагревается через десять минут после запуска.' },
  { id: 39, number: 'НР-0101', title: 'Падение давления на выходе Н-1', siteId: 2, status: 'New',
    description: 'Манометр показывает 2 бара при обычных 3,5.' },
  { id: 38, number: 'НР-0100', title: 'Замена муфты насоса Н-5', siteId: 7, status: 'Closed',
    description: 'На упругом элементе муфты обнаружены трещины.' },
  { id: 37, number: 'НР-0099', title: 'Повторный осмотр Н-5', siteId: 7, status: 'Cancelled',
    description: 'Осмотр уже выполнен при замене муфты.' }
])

let nextId = Math.max(...items.value.map(item => item.id)) + 1

export function addItem({ title, description, siteId }) {
  const number = 'НР-' + String(nextNumber++).padStart(4, '0')
  items.value.unshift({
    id: nextId++, number, title, description, siteId, status: 'New'
  })
  notice.value = 'Заявка ' + number + ' добавлена в журнал до перезагрузки страницы.'
}
