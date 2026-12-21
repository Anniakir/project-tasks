<script setup>
import { ref, onMounted } from 'vue'
import { getTasks, assignTask, changeTaskStatus, getUsers } from '../api/tasks.js'
import { currentUser } from '../services/auth.js'
import TaskTable from '../components/TaskTable.vue'

const items = ref([])
const users = ref([])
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

const loadUsers = async () => {
  if (currentUser.value?.role === 'Manager') {
    try {
      users.value = await getUsers()
    } catch (e) {
      users.value = []
    }
  } else {
    users.value = []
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
  loadUsers()
})
</script>

<template>
  <section>
    <div class="page-head">
      <div>
        <h2>Задачи</h2>
        <p class="page-sub">Список задач с учётом роли пользователя</p>
      </div>
      <button class="btn btn-secondary" @click="loadTasks" :disabled="state === 'loading'">Обновить</button>
    </div>

    <div v-if="actionMessage" class="alert alert-error">{{ actionMessage }}</div>

    <div class="card">
      <div v-if="state === 'loading'" class="state">Загрузка...</div>
      <div v-else-if="state === 'empty'" class="state">Записей пока нет</div>
      <div v-else-if="state === 'error'" class="alert alert-error">{{ errorMessage }}</div>
      <div v-else-if="state === 'data'">
        <TaskTable
          :items="items"
          :current-user="currentUser"
          :users="users"
          @assign="handleAssign"
          @change-status="handleChangeStatus"
        />
      </div>
    </div>
  </section>
</template>
