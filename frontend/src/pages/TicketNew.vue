<script setup>
import { computed, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { ArrowLeft } from '@lucide/vue'
import { addItem, sites } from '../ticketsStore.js'

const router = useRouter()
const emptyForm = () => ({ title: '', siteId: '', description: '' })
const form = reactive(emptyForm())
const attempted = ref(false)
const submitting = ref(false)

const errors = computed(() => {
  const result = {}
  if (!attempted.value) return result

  const title = form.title.trim()
  const description = form.description.trim()
  if (title.length < 5 || title.length > 80) {
    result.title = 'Введите от 5 до 80 символов в теме.'
  }
  if (!Number.isInteger(form.siteId) || form.siteId <= 0 || !Object.hasOwn(sites, form.siteId)) {
    result.siteId = 'Выберите участок из списка.'
  }
  if (description.length < 10 || description.length > 500) {
    result.description = 'Введите от 10 до 500 символов в описании.'
  }
  return result
})

async function createRequest(event) {
  if (submitting.value) return
  attempted.value = true
  const firstError = Object.keys(errors.value)[0]
  if (firstError) {
    event.currentTarget.elements.namedItem(firstError).focus()
    return
  }

  submitting.value = true
  addItem({
    title: form.title.trim(),
    siteId: form.siteId,
    description: form.description.trim()
  })
  attempted.value = false
  Object.assign(form, emptyForm())
  await router.push('/')
  submitting.value = false
}
</script>

<template>
  <section class="editor">
    <router-link class="back" to="/"><ArrowLeft aria-hidden="true"/>К заявкам</router-link>
    <form novalidate class="panel" @submit.prevent="createRequest">
      <h1>Новая заявка</h1>
      <label for="title">Тема <small>5–80 символов</small></label>
      <input v-focus id="title" name="title" v-model="form.title"
        :aria-invalid="!!errors.title" :aria-describedby="errors.title ? 'title-error' : undefined"
        required placeholder="Например, вибрация насоса Н-4">
      <p v-if="errors.title" id="title-error" role="alert">{{ errors.title }}</p>
      <label for="siteId">Производственный участок</label>
      <select id="siteId" name="siteId" v-model.number="form.siteId"
        :aria-invalid="!!errors.siteId" :aria-describedby="errors.siteId ? 'siteId-error' : undefined"
        required>
        <option value="">Выберите участок</option>
        <option v-for="(name, id) in sites" :key="id" :value="id">№ {{ id }} · {{ name }}</option>
      </select>
      <p v-if="errors.siteId" id="siteId-error" role="alert">{{ errors.siteId }}</p>
      <label for="description">Описание <small>10–500 символов</small></label>
      <textarea id="description" name="description" v-model="form.description"
        :aria-invalid="!!errors.description" :aria-describedby="errors.description ? 'description-error' : undefined"
        required rows="4"
        placeholder="Что произошло и при каких условиях?"></textarea>
      <p v-if="errors.description" id="description-error" role="alert">{{ errors.description }}</p>
      <p>Заявка останется в журнале до перезагрузки страницы.</p>
      <button class="primary" type="submit" :disabled="submitting">Создать заявку</button>
    </form>
  </section>
</template>

<style scoped>
[aria-invalid="true"] { border-color: #ac2020 }
[role="alert"] { margin: 4px 0 0 }
</style>
