<script setup>
import { computed } from 'vue'

const props = defineProps({
  items: { type: Array, required: true },
  currentUser: { type: Object, default: null }
})

const emit = defineEmits(['assign', 'change-status'])

const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Выполнена',
  Cancelled: 'Отменена'
}

const isManager = computed(() => props.currentUser?.role === 'Manager')
const isEmployee = computed(() => props.currentUser?.role === 'Employee')
const showActions = computed(() => isManager.value || isEmployee.value)

function canEmployeeAct(task) {
  return isEmployee.value && task.assigneeUserId === props.currentUser.id
}

function onAssign(task) {
  const input = window.prompt(`ID исполнителя для ${task.number} (например, 2):`)
  if (!input) return
  const id = parseInt(input, 10)
  if (!id) return
  emit('assign', { taskId: task.id, assigneeUserId: id })
}

function onInProgress(task) {
  emit('change-status', { taskId: task.id, status: 'InProgress' })
}

function onCancel(task) {
  if (!confirm(`Отменить задачу ${task.number}?`)) return
  emit('change-status', { taskId: task.id, status: 'Cancelled' })
}

function onClose(task) {
  const input = window.prompt(`Затраченные часы для ${task.number}:`)
  if (!input) return
  const hours = parseInt(input, 10)
  if (!hours || hours <= 0) return
  emit('change-status', { taskId: task.id, status: 'Closed', actualHours: hours })
}
</script>

<template>
  <table>
    <thead>
      <tr>
        <th>Номер</th>
        <th>Тема</th>
        <th>Проект</th>
        <th>Описание</th>
        <th>Исполнитель</th>
        <th>Статус</th>
        <th>Часы</th>
        <th v-if="showActions">Действия</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.number }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.projectId }}</td>
        <td class="description-cell">{{ item.description }}</td>
        <td>{{ item.assigneeUserId ?? '—' }}</td>
        <td>{{ statusLabels[item.status] || item.status }}</td>
        <td>{{ item.actualHours ?? '—' }}</td>
        <td v-if="showActions">
          <!-- Manager: назначить и отменить задачу в статусе New -->
          <template v-if="isManager && item.status === 'New'">
            <button @click="onAssign(item)">Назначить</button>
            <button @click="onCancel(item)">Отменить</button>
          </template>
          <!-- Employee: действия по своей задаче -->
          <template v-if="canEmployeeAct(item)">
            <button v-if="item.status === 'New'" @click="onInProgress(item)">В работу</button>
            <button v-if="item.status === 'InProgress'" @click="onClose(item)">Закрыть</button>
            <button v-if="item.status === 'New' || item.status === 'InProgress'" @click="onCancel(item)">Отменить</button>
          </template>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
table { border-collapse: collapse; width: 100%; max-width: 1200px; }
th, td { border: 1px solid #ccc; padding: 0.5rem; text-align: left; vertical-align: top; }
.description-cell { max-width: 300px; word-wrap: break-word; }
button { margin-right: 0.3rem; margin-bottom: 0.3rem; }
</style>
