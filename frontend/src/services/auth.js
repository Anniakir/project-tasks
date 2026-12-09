import { ref } from 'vue'

export const token = ref(localStorage.getItem('token') || '')
export const currentUser = ref(JSON.parse(localStorage.getItem('user') || 'null'))

export async function login(username, password) {
  const res = await fetch('http://localhost:5000/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password })
  })

  if (!res.ok) {
    const data = await res.json()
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