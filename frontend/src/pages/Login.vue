<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../services/auth.js'

const router = useRouter()
const username = ref('')
const password = ref('')
const error = ref('')
const isSubmitting = ref(false)

const onLogin = async () => {
  error.value = ''
  isSubmitting.value = true
  try {
    await login(username.value, password.value)
    router.push('/') // Успех — идем на список
  } catch (err) {
    error.value = err.message
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section>
    <h2>Вход в систему</h2>
    <div v-if="error" style="color: red; margin-bottom: 1rem;">{{ error }}</div>
    
    <form @submit.prevent="onLogin">
      <div>
        <label for="username">Логин</label>
        <input id="username" v-model="username" required />
      </div>
      <div>
        <label for="password">Пароль</label>
        <input id="password" type="password" v-model="password" required />
      </div>
      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Вход...' : 'Войти' }}
      </button>
    </form>
    
    <!-- ТУТ ИСПРАВЛЕН ПАРОЛЬ НА ПРАВИЛЬНЫЙ -->
    <p style="margin-top: 1rem; font-size: 0.9rem; color: #666;">
      Для теста: <b>manager</b> / <b>password</b> (Руководитель) или <b>employee</b> / <b>password</b> (Сотрудник)
    </p>
  </section>
</template>