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
  <header class="app-header">
    <div class="app-header-inner">
      <div class="brand">
        <span class="brand-mark">✓</span>
        <span class="brand-text">Учёт задач</span>
      </div>
      <nav class="app-nav">
        <router-link to="/" class="nav-link">Список</router-link>
        <router-link to="/new" class="nav-link">Создать</router-link>
        <template v-if="currentUser">
          <span class="user-chip">
            <span class="user-name">{{ currentUser.fullName }}</span>
            <span class="user-role">{{ currentUser.role }}</span>
          </span>
          <button class="btn btn-sm btn-secondary" @click="handleLogout">Выйти</button>
        </template>
        <router-link v-else to="/login" class="nav-link">Вход</router-link>
      </nav>
    </div>
  </header>
</template>

<style scoped>
.app-header {
  background: #fff;
  border-bottom: 1px solid #e5e7eb;
  position: sticky;
  top: 0;
  z-index: 10;
}
.app-header-inner {
  max-width: 1200px;
  margin: 0 auto;
  padding: 12px 16px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
  flex-wrap: wrap;
}
.brand {
  display: flex;
  align-items: center;
  gap: 8px;
  font-weight: 800;
  font-size: 18px;
  color: #111827;
}
.brand-mark {
  display: inline-flex;
  width: 28px;
  height: 28px;
  border-radius: 8px;
  background: #2563eb;
  color: #fff;
  align-items: center;
  justify-content: center;
  font-size: 16px;
}
.app-nav {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-wrap: wrap;
}
.nav-link {
  color: #374151;
  text-decoration: none;
  padding: 6px 10px;
  border-radius: 8px;
  font-weight: 600;
  font-size: 14px;
}
.nav-link:hover { background: #f3f4f6; }
.router-link-active { background: #eff6ff; color: #1d4ed8; }
.user-chip {
  display: flex;
  flex-direction: column;
  line-height: 1.1;
  padding: 4px 10px;
  background: #f3f4f6;
  border-radius: 8px;
  font-size: 12px;
}
.user-name { font-weight: 700; color: #111827; }
.user-role { color: #6b7280; }
</style>
