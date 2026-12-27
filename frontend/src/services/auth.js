import { computed, ref } from 'vue'
import { items, notice } from '../ticketsStore.js'

export const mockMode = import.meta.env.VITE_USE_MOCK === 'true'
export const apiBase = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
export const account = ref(null)
export const canCreate = computed(() => mockMode || account.value?.role === 'Dispatcher')

export function clearSession() {
  account.value = null
  items.value = []
  notice.value = ''
}

async function auth(path, method, body) {
  try {
    return await fetch(apiBase + '/api/auth/' + path, {
      method, credentials: 'include', cache: 'no-store',
      headers: body ? { 'Content-Type': 'application/json' } : {},
      body: JSON.stringify(body)
    })
  } catch {
    throw new Error('Нет связи с сервером. Проверьте подключение.')
  }
}

export async function restoreSession() {
  const response = await auth('me', 'GET')
  if (response.status === 401) return clearSession()
  if (!response.ok) throw new Error('Не удалось проверить вход.')
  const user = await response.json()
  if (account.value?.id !== user.id) clearSession()
  account.value = user
}

export async function login(login, password) {
  const response = await auth('login', 'POST', { login, password })
  if (response.status === 401) throw new Error('Неверный логин или пароль.')
  if (!response.ok) throw new Error('Не удалось войти. Проверьте данные и повторите попытку.')
  clearSession()
  account.value = await response.json()
}

export async function logout() {
  const response = await auth('logout', 'POST')
  if (!response.ok && response.status !== 401) throw new Error('Не удалось завершить сеанс.')
  clearSession()
}
