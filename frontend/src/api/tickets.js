import { mockGetTickets, mockCreateTicket } from './mockTickets.js'

import { mockMode, apiBase, clearSession } from '../services/auth.js'

const endpoint = apiBase + '/api/repair-requests'

async function request(method, body) {
  let response
  if (mockMode) {
    response = method === 'GET' ? await mockGetTickets() : await mockCreateTicket(body)
  } else {
    try {
      response = await fetch(endpoint, {
        method, credentials: 'include', cache: 'no-store',
        headers: body ? { 'Content-Type': 'application/json' } : {},
        body: JSON.stringify(body)
      })
    } catch (cause) {
      throw new Error('Нет связи с сервером. Проверьте подключение.', { cause })
    }
  }

  if (!response.ok) {
    if (response.status === 401) {
      clearSession()
      window.location.replace('/login')
      throw new Error('Сеанс завершён. Войдите снова.')
    }
    const message = response.status === 403 ? 'Недостаточно прав для этого действия.'
      : response.status === 400 ? 'Проверьте поля заявки.'
      : response.status === 500 ? 'Сервер не смог обработать запрос.'
      : 'Запрос отклонён. Код HTTP ' + response.status + '.'
    throw Object.assign(new Error(message), { status: response.status })
  }

  if (mockMode) return response.data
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
