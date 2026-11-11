// Учебная "база данных" внутри Mock
let mockDb = [
  { id: 1, number: 'TASK-2026-0001', title: 'Подготовить смету по проекту', projectId: 2, description: 'Описание', status: 'New' },
  { id: 2, number: 'TASK-2026-0002', title: 'Согласовать планировку', projectId: 1, description: 'Описание', status: 'InProgress' }
]

// Вспомогательная функция для задержки (имитация сети)
const delay = (ms) => new Promise(resolve => setTimeout(resolve, ms))

export async function mockGetTasks() {
  await delay(500) // Задержка 500 мс
  return { ok: true, status: 200, data: [...mockDb] }
}

export async function mockCreateTask(body) {
  await delay(500)

  // Имитация ошибки 500 (если включен флаг force500)
  if (body.force500) {
    return { ok: false, status: 500, data: { message: 'Внутренняя ошибка сервера' } }
  }

  // Имитация ошибки 400 (плохие данные)
  if (body.title.length < 5) {
    return { ok: false, status: 400, data: { message: 'Некорректные данные' } }
  }

  // Успешное создание
  const newTask = {
    id: mockDb.length + 1,
    number: `TASK-2026-000${mockDb.length + 1}`, // Сервер сам выдает номер
    title: body.title,
    projectId: body.projectId,
    description: body.description,
    status: 'New'
  }
  
  mockDb.push(newTask)
  return { ok: true, status: 201, data: newTask }
}