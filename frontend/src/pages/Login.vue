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
    router.push('/')
  } catch (err) {
    error.value = err.message
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section class="login-page">
    <div class="card login-card">
      <h2>Вход в систему</h2>
      <div v-if="error" class="alert alert-error">{{ error }}</div>

      <form @submit.prevent="onLogin">
        <div class="form-group">
          <label for="username">Логин</label>
          <input id="username" v-model="username" required />
        </div>
        <div class="form-group">
          <label for="password">Пароль</label>
          <input id="password" type="password" v-model="password" required />
        </div>
        <button type="submit" class="btn btn-primary btn-block" :disabled="isSubmitting">
          {{ isSubmitting ? 'Вход...' : 'Войти' }}
        </button>
      </form>

      <p class="hint">
        Для теста: <b>manager</b> / <b>password</b> (Руководитель) или
        <b>employee</b> / <b>password</b> (Сотрудник)
      </p>
    </div>
  </section>
</template>
