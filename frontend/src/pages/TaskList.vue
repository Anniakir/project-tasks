<script setup>
import { ref, onMounted } from 'vue'
import { getTasks } from '../api/tasks.js'
import TaskTable from '../components/TaskTable.vue'

const items = ref([])
const state = ref('loading') // 'loading' | 'empty' | 'data' | 'error'
const errorMessage = ref('')

const loadTasks = async () => {
  state.value = 'loading'
  try {
    const data = await getTasks()
    items.value = data
    state.value = data.length === 0 ? 'empty' : 'data'
  } catch (err) {
    state.value = 'error'
    errorMessage.value = err.message || 'Не удалось загрузить задачи'
  }
}

// Запускаем загрузку при открытии страницы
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

    <!-- 4 состояния интерфейса -->
    <div v-if="state === 'loading'"> Загрузка...</div>
    
    <div v-else-if="state === 'empty'"> Записей пока нет</div>
    
    <div v-else-if="state === 'error'" style="color: red;">
      {{ errorMessage }}
    </div>

    <div v-else-if="state === 'data'">
      <TaskTable :items="items" />
    </div>
  </section>
</template>