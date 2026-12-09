<script setup>
import { currentUser, logout } from '../services/auth.js'
import { useRouter } from 'vue-router'

const router = useRouter()
const handleLogout = () => {
  logout()
  router.push('/login')
}
</script>

<template>
  <header>
    <h1>Система учёта задач</h1>
    <nav>
      <router-link to="/">Список</router-link> |
      <router-link to="/new">Создать</router-link> |
      
      <span v-if="currentUser">
        <b>{{ currentUser.fullName }} ({{ currentUser.role }})</b>
        <button @click="handleLogout" style="margin-left: 10px;">Выйти</button>
      </span>
      <router-link v-else to="/login">Вход</router-link>
    </nav>
  </header>
</template>