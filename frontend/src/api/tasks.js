import { token } from '../services/auth.js'
import { mockGetTasks, mockCreateTask } from './mockTasks.js'

const USE_MOCK = false
const baseUrl = import.meta.env.VITE_API_BASE_URL

export async function getTasks() {
  if (USE_MOCK) {
    const res = await mockGetTasks()
    if (!res.ok) throw new Error(res.data.message)
    return res.data
  }
  const response = await fetch(`${baseUrl}/api/tasks`, {
    headers: { 'Authorization': `Bearer ${token.value}` }
  })
  if (!response.ok) {
    const error = new Error('Ошибка при загрузке')
    error.status = response.status
    throw error
  }
  return await response.json()
}

export async function createTask(body) {
  if (USE_MOCK) {
    const res = await mockCreateTask(body)
    if (!res.ok) {
      const error = new Error(res.data.message)
      error.status = res.status
      throw error
    }
    return res.data
  }
  const response = await fetch(`${baseUrl}/api/tasks`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token.value}`
    },
    body: JSON.stringify(body)
  })
  if (!response.ok) {
    const error = new Error('Ошибка при создании')
    error.status = response.status
    throw error
  }
  return await response.json()
}

export async function assignTask(id, assigneeUserId) {
  const response = await fetch(`${baseUrl}/api/tasks/${id}/assignee`, {
    method: 'PATCH',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token.value}`
    },
    body: JSON.stringify({ assigneeUserId })
  })
  if (!response.ok) {
    const error = new Error('Ошибка назначения')
    error.status = response.status
    try {
      const data = await response.json()
      if (data.error) error.message = data.error
    } catch (e) { /* ignore */ }
    throw error
  }
  return await response.json()
}

export async function changeTaskStatus(id, status, actualHours) {
  const body = { status }
  if (actualHours !== undefined && actualHours !== null) body.actualHours = actualHours
  const response = await fetch(`${baseUrl}/api/tasks/${id}/status`, {
    method: 'PATCH',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token.value}`
    },
    body: JSON.stringify(body)
  })
  if (!response.ok) {
    const error = new Error('Ошибка смены статуса')
    error.status = response.status
    try {
      const data = await response.json()
      if (data.error) error.message = data.error
    } catch (e) { /* ignore */ }
    throw error
  }
  return await response.json()
}

export async function getUsers() {
  const response = await fetch(`${baseUrl}/api/users`, {
    headers: { 'Authorization': `Bearer ${token.value}` }
  })
  if (!response.ok) {
    const error = new Error('Ошибка при загрузке пользователей')
    error.status = response.status
    throw error
  }
  return await response.json()
}
