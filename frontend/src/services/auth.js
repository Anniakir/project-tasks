import { ref } from 'vue'

const baseUrl = import.meta.env.VITE_API_BASE_URL

export const token = ref(localStorage.getItem('token') || '')
export const currentUser = ref(JSON.parse(localStorage.getItem('user') || 'null'))

export async function login(username, password) {
  const res = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password })
  })
  if (!res.ok) {
    let data = {}
    try { data = await res.json() } catch (e) { /* ignore */ }
    throw new Error(data.error || 'Ошибка входа')
  }
  const data = await res.json()
  token.value = data.token
  currentUser.value = data.user
  localStorage.setItem('token', data.token)
  localStorage.setItem('user', JSON.stringify(data.user))
  return data.user
}

export function logout() {
  token.value = ''
  currentUser.value = null
  localStorage.removeItem('token')
  localStorage.removeItem('user')
}
