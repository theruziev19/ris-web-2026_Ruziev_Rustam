<script setup>
import { useRouter } from 'vue-router'
import { ArrowLeft } from '@lucide/vue'
import { ref } from 'vue'
import { addTicket, sites } from '../ticketsStore.js'

const router = useRouter()
const error = ref('')
function createRequest(event) {
  const values = new FormData(event.target)
  const title = values.get('title').trim()
  const description = values.get('description').trim()
  if (title.length < 5 || description.length < 10) {
    error.value = 'Введите минимум 5 символов в теме и 10 в описании без пробелов по краям.'
    event.target.elements[title.length < 5 ? 'title' : 'description'].focus()
    return
  }
  addTicket({ title, description, siteId: Number(values.get('siteId')) })
  router.push('/')
}
</script>

<template>
  <section class="editor">
    <router-link class="back" to="/"><ArrowLeft aria-hidden="true"/>К заявкам</router-link>
    <form class="panel" @submit.prevent="createRequest">
      <h1>Новая заявка</h1>
      <label for="title">Тема <small>5–80 символов</small></label>
      <input v-focus id="title" name="title" minlength="5" maxlength="80" required placeholder="Например, вибрация насоса Н-4">
      <label for="siteId">Производственный участок</label>
      <select id="siteId" name="siteId" required>
        <option value="">Выберите участок</option>
        <option v-for="(name, id) in sites" :key="id" :value="id">№ {{ id }} · {{ name }}</option>
      </select>
      <label for="description">Описание <small>10–500 символов</small></label>
      <textarea id="description" name="description" minlength="10" maxlength="500" required rows="4"
        placeholder="Что произошло и при каких условиях?"></textarea>
      <p v-if="error" role="alert">{{ error }}</p>
      <p>Заявка останется в журнале до перезагрузки страницы.</p>
      <button class="primary" type="submit">Создать заявку</button>
    </form>
  </section>
</template>
