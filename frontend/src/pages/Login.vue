<script setup>
import { useRouter } from 'vue-router'
import { ArrowLeft } from '@lucide/vue'
import { notice } from '../ticketsStore.js'

const router = useRouter()
function demoLogin(event) {
  event.target.reset()
  notice.value = 'Открыт учебный журнал. Проверка учётной записи отключена.'
  router.push('/')
}
</script>

<template>
  <section class="editor login">
    <router-link class="back" to="/"><ArrowLeft aria-hidden="true"/>К заявкам</router-link>
    <form class="panel" @submit.prevent="demoLogin">
      <h1>Вход в систему</h1>
      <p>Учебная форма. Используйте вымышленные данные. Логин и пароль никуда не отправляются.</p>
      <label for="login">Логин</label>
      <input v-focus id="login" name="login" autocomplete="username" required>
      <label for="password">Пароль</label>
      <input id="password" type="password" name="password" autocomplete="current-password" required>
      <button class="primary" type="submit">Войти</button>
    </form>
  </section>
</template>
