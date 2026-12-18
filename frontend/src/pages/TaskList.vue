<script setup>
import { ref, onMounted } from 'vue'
import { getTasks, assignTask, changeTaskStatus } from '../api/tasks.js'
import { currentUser } from '../services/auth.js'
import TaskTable from '../components/TaskTable.vue'

const items = ref([])
const state = ref('loading')
const errorMessage = ref('')
const actionMessage = ref('')

const loadTasks = async () => {
  state.value = 'loading'
  errorMessage.value = ''
  try {
    const data = await getTasks()
    items.value = data
    state.value = data.length === 0 ? 'empty' : 'data'
  } catch (err) {
    state.value = 'error'
    errorMessage.value = err.message || 'Не удалось загрузить задачи'
  }
}

const handleAssign = async ({ taskId, assigneeUserId }) => {
  actionMessage.value = ''
  try {
    await assignTask(taskId, assigneeUserId)
    await loadTasks()
  } catch (err) {
    actionMessage.value = `Ошибка назначения: ${err.message}`
  }
}

const handleChangeStatus = async ({ taskId, status, actualHours }) => {
  actionMessage.value = ''
  try {
    await changeTaskStatus(taskId, status, actualHours)
    await loadTasks()
  } catch (err) {
    actionMessage.value = `Ошибка смены статуса: ${err.message}`
  }
}

onMounted(() => {
  loadTasks()
})
</script>

<template>
  <section>
    <div style="display: flex; justify-content: space-between; align-items: center;">
      <h2>Задачи</h2>
      <button @click="loadTasks" :disabled="state === 'loading'">Обновить</button>
    </div>

    <div v-if="actionMessage" style="color: red; margin: 0.5rem 0;">
      {{ actionMessage }}
    </div>

    <div v-if="state === 'loading'">Загрузка...</div>
    <div v-else-if="state === 'empty'">Записей пока нет</div>
    <div v-else-if="state === 'error'" style="color: red;">{{ errorMessage }}</div>
    <div v-else-if="state === 'data'">
      <TaskTable
        :items="items"
        :current-user="currentUser"
        @assign="handleAssign"
        @change-status="handleChangeStatus"
      />
    </div>
  </section>
</template>
