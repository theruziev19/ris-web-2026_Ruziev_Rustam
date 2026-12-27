<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { ClipboardList, LogIn, LogOut, Plus } from '@lucide/vue'
import { account, canCreate, logout, mockMode } from '../services/auth.js'

const roles = { Dispatcher: 'Диспетчер', Engineer: 'Инженер', ChiefEngineer: 'Главный инженер' }
const router = useRouter()
const failure = ref('')
async function signOut() {
  failure.value = ''
  try {
    await logout()
    await router.replace('/login')
  } catch (error) {
    failure.value = error.message
  }
}
</script>

<template>
  <header>
    <nav aria-label="Основная навигация">
      <div class="brand"><img src="/pump.svg" alt="" width="40" height="40">
        <div>Казань-1<small>Насосная станция № 1</small></div>
      </div>
      <router-link v-if="account || mockMode" to="/">
        <ClipboardList aria-hidden="true"/>Заявки
      </router-link>
      <router-link v-if="canCreate" to="/new"><Plus aria-hidden="true"/>Создать</router-link>
      <router-link v-if="mockMode" to="/login"><LogIn aria-hidden="true"/>Вход</router-link>
      <template v-if="account">
        <div class="identity">{{ account.name }}<small>{{ roles[account.role] }}</small></div>
        <button type="button" @click="signOut"><LogOut aria-hidden="true"/>Выйти</button>
      </template>
    </nav>
    <p v-if="failure" role="alert">{{ failure }}</p>
  </header>
</template>

<style scoped>
nav { min-height:80px }
nav > .brand:only-child { padding:14px 0 }
.identity { margin-left:auto; font-size:14px; text-align:right }
.identity small { display:block; color:#c2d7df }
nav button:hover { color:#62e8d2 }
[role=alert] { background:white; padding:12px; text-align:center }
@media (max-width: 900px) {
  nav { gap:8px; flex-wrap:wrap }
  .brand { margin-right:0 }
  .identity { order:-1; margin:0; font-size:13px }
  nav:has(.identity) .brand { order:-2; width:auto; margin-right:auto }
}
@media (max-width: 760px) {
  .identity { max-width:42% }
  nav a, nav button { padding:0 3px; font-size:14px; gap:4px }
  nav:has(.identity) { display:grid; grid-template-columns:repeat(3,1fr) }
  nav:has(.identity) .brand { grid-column:1/3 }
  .identity { max-width:none }
  nav button { grid-column:3 }
}
</style>
