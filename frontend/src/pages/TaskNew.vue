<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTask } from '../api/tasks.js'

const router = useRouter()
const isSubmitting = ref(false) // Защита от двойного клика
const globalError = ref('') // Для ошибок 500 и сети

const form = ref({
  title: '',
  projectId: 0,
  description: '',
  force500: false // Тестовый флаг для имитации 500 ошибки
})

const errors = ref({ title: '', projectId: '', description: '' })

const onCreate = async () => {
  if (isSubmitting.value) return // Если уже отправляем, игнорируем клик

  errors.value = { title: '', projectId: '', description: '' }
  globalError.value = ''
  let isValid = true

  // Валидация
  const trimmedTitle = form.value.title.trim()
  if (trimmedTitle.length < 5 || trimmedTitle.length > 80) {
    errors.value.title = 'Тема: от 5 до 80 символов'
    isValid = false
  }
  if (form.value.projectId <= 0) {
    errors.value.projectId = 'Номер проекта должен быть больше 0'
    isValid = false
  }
  const trimmedDesc = form.value.description.trim()
  if (trimmedDesc.length < 10 || trimmedDesc.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
    isValid = false
  }

  if (!isValid) return

  // Отправка на сервер (или mock)
  isSubmitting.value = true
  try {
    await createTask({
      title: trimmedTitle,
      projectId: form.value.projectId,
      description: trimmedDesc,
      force500: form.value.force500 // Передаем флаг для теста
    })
    
    // Успех: переходим на список
    router.push('/')
  } catch (err) {
    // Обработка ошибок
    if (err.status === 400) {
      globalError.value = 'Проверьте поля. Сервер отклонил данные (400)'
    } else if (err.status === 500) {
      globalError.value = 'Сервер не смог обработать запрос (500)'
    } else {
      globalError.value = 'Нет связи с сервером. Проверьте подключение.'
    }
  } finally {
    isSubmitting.value = false // Снимаем блокировку в любом случае
  }
}
</script>

<template>
  <section>
    <h2>Новая задача</h2>
    
    <div v-if="globalError" style="color: red; margin-bottom: 1rem; font-weight: bold;">
      {{ globalError }}
    </div>

    <form @submit.prevent="onCreate">
      <div class="form-group">
        <label for="title">Тема, 5–80 символов</label>
        <input id="title" v-model="form.title" autofocus :disabled="isSubmitting" />
        <span v-if="errors.title" class="error">{{ errors.title }}</span>
      </div>

      <div class="form-group">
        <label for="projectId">Номер проекта</label>
        <input id="projectId" type="number" v-model.number="form.projectId" :disabled="isSubmitting" />
        <span v-if="errors.projectId" class="error">{{ errors.projectId }}</span>
      </div>

      <div class="form-group">
        <label for="description">Описание, 10–500 символов</label>
        <textarea id="description" v-model="form.description" :disabled="isSubmitting"></textarea>
        <span v-if="errors.description" class="error">{{ errors.description }}</span>
      </div>

      <!-- Чекбокс для тестирования 500 ошибки -->
      <div class="form-group" style="background: #ffeeba; padding: 0.5rem;">
        <label>
          <input type="checkbox" v-model="form.force500" :disabled="isSubmitting" />
          Смоделировать ошибку сервера (500) при отправке
        </label>
      </div>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём...' : 'Создать' }}
      </button>
    </form>
  </section>
</template>

<style scoped>
.form-group { margin-bottom: 1rem; }
label { display: block; margin-bottom: 0.2rem; font-weight: bold; }
input, textarea { width: 100%; max-width: 400px; padding: 0.4rem; font-size: 1rem; }
textarea { min-height: 80px; }
.error { color: red; font-size: 0.9rem; display: block; margin-top: 0.2rem; }
button { padding: 0.5rem 1rem; font-size: 1rem; cursor: pointer; }
button:disabled { background: #ccc; cursor: not-allowed; }
</style>