<script setup>
import { computed, reactive, watch } from 'vue'

const props = defineProps({
  items: { type: Array, required: true },
  currentUser: { type: Object, default: null },
  users: { type: Array, default: () => [] }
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

const selectedAssignees = reactive({})

watch(
  () => props.items,
  (newItems) => {
    Object.keys(selectedAssignees).forEach(k => delete selectedAssignees[k])
    for (const item of newItems) {
      selectedAssignees[item.id] = item.assigneeUserId ?? ''
    }
  },
  { immediate: true }
)

function canEmployeeAct(task) {
  return isEmployee.value && task.assigneeUserId === props.currentUser.id
}

function onAssign(task) {
  const assigneeId = selectedAssignees[task.id]
  if (!assigneeId) {
    alert('Выберите исполнителя из списка')
    return
  }
  emit('assign', { taskId: task.id, assigneeUserId: Number(assigneeId) })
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
  <div class="table-wrap">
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
          <td class="number-cell">{{ item.number }}</td>
          <td>{{ item.title }}</td>
          <td>{{ item.projectId }}</td>
          <td class="description-cell">{{ item.description }}</td>
          <td>{{ item.assigneeName || '—' }}</td>
          <td>
            <span class="badge" :class="'badge-' + item.status">
              {{ statusLabels[item.status] || item.status }}
            </span>
          </td>
          <td>{{ item.actualHours ?? '—' }}</td>
          <td v-if="showActions">
            <div v-if="isManager && item.status === 'New'" class="actions-col">
              <div class="assign-row">
                <select v-model.number="selectedAssignees[item.id]" class="assign-select">
                  <option value="">Исполнитель...</option>
                  <option v-for="u in users" :key="u.id" :value="u.id">{{ u.fullName }}</option>
                </select>
                <button class="btn btn-sm btn-primary" @click="onAssign(item)" :disabled="!selectedAssignees[item.id]">Назначить</button>
              </div>
              <button class="btn btn-sm btn-secondary" @click="onCancel(item)">Отменить</button>
            </div>
            <div v-if="canEmployeeAct(item)" class="actions-col">
              <button v-if="item.status === 'New'" class="btn btn-sm btn-primary" @click="onInProgress(item)">В работу</button>
              <button v-if="item.status === 'InProgress'" class="btn btn-sm btn-primary" @click="onClose(item)">Закрыть</button>
              <button v-if="item.status === 'New' || item.status === 'InProgress'" class="btn btn-sm btn-secondary" @click="onCancel(item)">Отменить</button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.table-wrap { overflow-x: auto; }
.number-cell { white-space: nowrap; font-family: ui-monospace, SFMono-Regular, Menlo, monospace; font-size: 13px; }
.description-cell { max-width: 320px; word-wrap: break-word; }
.actions-col { display: flex; flex-direction: column; gap: 4px; align-items: flex-start; }
.assign-row { display: flex; gap: 6px; align-items: center; flex-wrap: wrap; }
.assign-select { max-width: 180px; padding: 6px 8px; font-size: 13px; }
</style>
