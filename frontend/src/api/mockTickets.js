import { sites } from '../ticketsStore.js'

const delay = () => new Promise(resolve => setTimeout(resolve, 500))
const force500 = import.meta.env?.VITE_FORCE_500 === 'true'
let nextNumber = 105
const records = [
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
]

let nextId = Math.max(...records.map(item => item.id)) + 1


export async function mockGetTickets() {
  await delay()
  return { ok: true, status: 200, data: structuredClone(records) }
}

export async function mockCreateTicket(body) {
  await delay()
  if (force500 || body.force500) return { ok: false, status: 500, data: null }
  const title = typeof body.title === 'string' ? body.title.trim() : ''
  const description = typeof body.description === 'string' ? body.description.trim() : ''
  const { siteId } = body
  if (title.length < 5 || title.length > 80 || description.length < 10 ||
      description.length > 500 || !Number.isInteger(siteId) || !Object.hasOwn(sites, siteId)) {
    return { ok: false, status: 400, data: null }
  }
  const number = 'НР-' + String(nextNumber++).padStart(4, '0')
  const ticket = { id: nextId++, number, title, description, siteId, status: 'New' }
  records.unshift(ticket)
  return { ok: true, status: 201, data: { ...ticket } }
}
