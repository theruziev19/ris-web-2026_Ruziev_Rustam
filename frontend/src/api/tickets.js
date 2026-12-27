import { mockGetTickets, mockCreateTicket } from './mockTickets.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'
const baseUrl = import.meta.env.VITE_API_BASE_URL
const endpoint = baseUrl + '/api/repair-requests'

async function request(method, body) {
  let response
  if (USE_MOCK) {
    response = method === 'GET' ? await mockGetTickets() : await mockCreateTicket(body)
  } else {
    try {
      response = await fetch(endpoint, {
        method,
        headers: body ? { 'Content-Type': 'application/json' } : {},
        body: JSON.stringify(body)
      })
    } catch (cause) {
      throw new Error('Нет связи с сервером. Проверьте подключение.', { cause })
    }
  }

  if (!response.ok) {
    const message = response.status === 400 ? 'Проверьте поля заявки.'
      : response.status === 500 ? 'Сервер не смог обработать запрос.'
      : 'Запрос отклонён. Код HTTP ' + response.status + '.'
    throw Object.assign(new Error(message), { status: response.status })
  }

  if (USE_MOCK) return response.data
  try {
    return await response.json()
  } catch (cause) {
    throw new Error('Сервер вернул некорректный ответ.', { cause })
  }
}

export function getTickets() {
  return request('GET')
}

export function createTicket({ title, siteId, description }) {
  return request('POST', { title, siteId, description })
}
