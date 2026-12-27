<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { Eye, EyeOff, LogIn } from '@lucide/vue'
import { login } from '../services/auth.js'

const router = useRouter()
const pending = ref(false)
const visible = ref(false)
const error = ref('')

async function submit(event) {
  if (pending.value) return
  const fields = event.currentTarget.elements
  error.value = ''
  pending.value = true
  try {
    await login(fields.login.value.trim(), fields.password.value)
    fields.password.value = ''
    await router.replace('/')
  } catch (e) {
    error.value = e.message
    fields.password.focus()
  } finally {
    pending.value = false
  }
}
</script>

<template>
  <section class="editor login">
    <form class="panel" @submit.prevent="submit">
      <h1>Вход в журнал</h1>
      <p>Заявки на ремонт насосного оборудования</p>
      <label for="login">Логин</label>
      <input v-focus id="login" name="login" autocomplete="username" autocapitalize="none"
        spellcheck="false" maxlength="80" required>
      <label for="password">Пароль</label>
      <div class="password">
        <input id="password" name="password" :type="visible ? 'text' : 'password'"
          autocomplete="current-password" maxlength="256" required>
        <button type="button" :aria-label="visible ? 'Скрыть пароль' : 'Показать пароль'"
          @click="visible = !visible">
          <component :is="visible ? EyeOff : Eye" aria-hidden="true"/>
        </button>
      </div>
      <p v-if="error" role="alert">{{ error }}</p>
      <button class="primary" type="submit" :disabled="pending">
        <LogIn aria-hidden="true"/>{{ pending ? 'Вход…' : 'Войти' }}
      </button>
    </form>
  </section>
</template>

<style scoped>
.password { position:relative }
.password input { padding-right:48px }
.password button { position:absolute; top:1px; right:1px; margin:0; width:44px; color:var(--muted) }
.login { margin-top:clamp(0px,5vh,60px) }
h1 { font-size:30px }
</style>
