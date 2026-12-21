<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <AppHeader />
  <main class="app-main">
    <router-view />
  </main>
</template>

<style>
:root {
  --bg: #f3f6fb;
  --card: #ffffff;
  --text: #1f2937;
  --muted: #6b7280;
  --border: #e5e7eb;
  --primary: #2563eb;
  --primary-hover: #1d4ed8;
  --danger: #dc2626;
}

* { box-sizing: border-box; }
body {
  margin: 0;
  font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif;
  background: var(--bg);
  color: var(--text);
  line-height: 1.5;
}

.app-main {
  max-width: 1200px;
  margin: 0 auto;
  padding: 24px 16px 48px;
}

h1, h2, h3 { margin: 0 0 12px; }
h2 { font-size: 22px; }

.card {
  background: var(--card);
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, .08), 0 1px 2px rgba(0, 0, 0, .04);
  padding: 20px;
}

.page-head {
  display: flex;
  justify-content: space-between;
  align-items: flex-end;
  margin-bottom: 16px;
  gap: 12px;
  flex-wrap: wrap;
}
.page-sub { margin: 4px 0 0; color: var(--muted); font-size: 14px; }

.btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 6px;
  padding: 8px 14px;
  border-radius: 8px;
  border: 1px solid transparent;
  font: inherit;
  font-weight: 600;
  font-size: 14px;
  cursor: pointer;
  transition: background .15s, border-color .15s, opacity .15s;
}
.btn:disabled { opacity: .55; cursor: not-allowed; }
.btn-primary { background: var(--primary); color: #fff; }
.btn-primary:hover:not(:disabled) { background: var(--primary-hover); }
.btn-secondary { background: #fff; color: #374151; border-color: #d1d5db; }
.btn-secondary:hover:not(:disabled) { background: #f3f4f6; }
.btn-sm { padding: 6px 10px; font-size: 13px; }
.btn-block { width: 100%; }

input, select, textarea {
  width: 100%;
  padding: 8px 10px;
  border: 1px solid #d1d5db;
  border-radius: 8px;
  font: inherit;
  background: #fff;
  color: var(--text);
}
input:focus, select:focus, textarea:focus {
  outline: none;
  border-color: var(--primary);
  box-shadow: 0 0 0 3px rgba(37, 99, 235, .15);
}
input:disabled, select:disabled, textarea:disabled { background: #f9fafb; color: var(--muted); }

label { display: block; font-weight: 600; margin-bottom: 6px; font-size: 14px; }
.error { color: var(--danger); font-size: 13px; margin-top: 4px; display: block; }

.alert { padding: 10px 12px; border-radius: 8px; margin-bottom: 12px; font-size: 14px; }
.alert-error { background: #fee2e2; color: #991b1b; border: 1px solid #fecaca; }
.state { padding: 24px; text-align: center; color: var(--muted); }

table { width: 100%; border-collapse: collapse; }
th, td {
  padding: 10px 12px;
  text-align: left;
  border-bottom: 1px solid var(--border);
  vertical-align: top;
}
th {
  background: #f9fafb;
  font-size: 12px;
  text-transform: uppercase;
  letter-spacing: .04em;
  color: var(--muted);
  font-weight: 700;
}
tbody tr:hover { background: #f9fafb; }

.badge {
  display: inline-block;
  padding: 3px 9px;
  border-radius: 999px;
  font-size: 12px;
  font-weight: 600;
  white-space: nowrap;
}
.badge-New { background: #dbeafe; color: #1d4ed8; }
.badge-InProgress { background: #fef3c7; color: #b45309; }
.badge-Closed { background: #dcfce7; color: #15803d; }
.badge-Cancelled { background: #fee2e2; color: #b91c1c; }

.form-card { max-width: 640px; }
.form-group { margin-bottom: 16px; }
.checkbox-row {
  display: flex;
  align-items: center;
  gap: 8px;
  background: #fffbeb;
  padding: 10px 12px;
  border-radius: 8px;
  border: 1px solid #fde68a;
  margin-bottom: 16px;
}
.checkbox-row input { width: auto; }
.checkbox-row label { margin: 0; font-weight: 500; }

.login-page { display: flex; justify-content: center; padding-top: 32px; }
.login-card { width: 100%; max-width: 400px; }
.hint { margin-top: 16px; font-size: 13px; color: var(--muted); background: #f9fafb; padding: 10px; border-radius: 8px; }
</style>
