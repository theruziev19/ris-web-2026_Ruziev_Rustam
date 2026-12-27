import { mockGetTickets, mockCreateTicket } from './mockTickets.js'

import { mockMode, apiBase, clearSession } from '../services/auth.js'

const endpoint = '/api/repair-requests'

async function request(method, body, path = endpoint) {
  let response
  if (mockMode) {
    if (path !== endpoint) throw new Error('Для этой операции нужен сервер.')
    response = method === 'GET' ? await mockGetTickets() : await mockCreateTicket(body)
  } else {
    try {
      response = await fetch(apiBase + path, {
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
      : response.status === 404 ? 'Запись недоступна. Обновите журнал.'
      : response.status === 409 ? 'Состояние заявки изменилось. Обновите журнал.'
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

export function getEngineers() {
  return request('GET', undefined, '/api/engineers')
}

export function assignEngineer(id, assigneeUserId) {
  return request('PATCH', { assigneeUserId }, endpoint + '/' + id + '/assignee')
}

export function startRepair(id) {
  return request('PATCH', { status: 'InProgress' }, endpoint + '/' + id + '/status')
}
