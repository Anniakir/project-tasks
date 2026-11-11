import { mockGetTasks, mockCreateTask } from './mockTasks.js'

// Переключатель: true - используем Mock, false - реальный сервер (fetch)
const USE_MOCK = true 
const baseUrl = import.meta.env.VITE_API_BASE_URL

export async function getTasks() {
  if (USE_MOCK) {
    const res = await mockGetTasks()
    if (!res.ok) throw new Error(res.data.message)
    return res.data
  }

  // Реальный запрос на сервер (сработает, когда появится C#)
  const response = await fetch(`${baseUrl}/api/tasks`)
  if (!response.ok) throw new Error('Ошибка при загрузке')
  return await response.json()
}

export async function createTask(body) {
  if (USE_MOCK) {
    const res = await mockCreateTask(body)
    if (!res.ok) {
      const error = new Error(res.data.message)
      error.status = res.status // Сохраняем код ошибки (400 или 500)
      throw error
    }
    return res.data
  }

  const response = await fetch(`${baseUrl}/api/tasks`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
  })
  
  if (!response.ok) {
    const error = new Error('Ошибка при создании')
    error.status = response.status
    throw error
  }
  return await response.json()
}