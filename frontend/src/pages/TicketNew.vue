<script setup>
import { computed, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { ArrowLeft } from '@lucide/vue'
import { createTicket } from '../api/tickets.js'
import { onBeforeRouteLeave } from 'vue-router'
import { items, notice, sites } from '../ticketsStore.js'

const router = useRouter()
const emptyForm = () => ({ title: '', siteId: '', description: '' })
const form = reactive(emptyForm())
const attempted = ref(false)
const isSubmitting = ref(false)
const failure = ref('')
onBeforeRouteLeave(() => !isSubmitting.value)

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
  if (isSubmitting.value) return
  failure.value = ''
  attempted.value = true
  const firstError = Object.keys(errors.value)[0]
  if (firstError) {
    event.currentTarget.elements.namedItem(firstError).focus()
    return
  }

  isSubmitting.value = true
  try {
    const created = await createTicket({
      title: form.title.trim(),
      siteId: form.siteId,
      description: form.description.trim()
    })
    items.value.unshift(created)
    notice.value = 'Заявка ' + created.number + ' создана.'
    attempted.value = false
    Object.assign(form, emptyForm())
  } catch (error) {
    failure.value = error.message
    return
  } finally {
    isSubmitting.value = false
  }
  await router.push('/')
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
        :disabled="isSubmitting" required placeholder="Например, вибрация насоса Н-4">
      <p v-if="errors.title" id="title-error" role="alert">{{ errors.title }}</p>
      <label for="siteId">Производственный участок</label>
      <select id="siteId" name="siteId" v-model.number="form.siteId"
        :aria-invalid="!!errors.siteId" :aria-describedby="errors.siteId ? 'siteId-error' : undefined"
        :disabled="isSubmitting" required>
        <option value="">Выберите участок</option>
        <option v-for="(name, id) in sites" :key="id" :value="id">№ {{ id }} · {{ name }}</option>
      </select>
      <p v-if="errors.siteId" id="siteId-error" role="alert">{{ errors.siteId }}</p>
      <label for="description">Описание <small>10–500 символов</small></label>
      <textarea id="description" name="description" v-model="form.description"
        :aria-invalid="!!errors.description" :aria-describedby="errors.description ? 'description-error' : undefined"
        :disabled="isSubmitting" required rows="4"
        placeholder="Что произошло и при каких условиях?"></textarea>
      <p v-if="errors.description" id="description-error" role="alert">{{ errors.description }}</p>
      <p v-if="failure" role="alert">{{ failure }}</p>
      <button class="primary" type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём…' : 'Создать заявку' }}
      </button>
    </form>
  </section>
</template>

<style scoped>
button:disabled { opacity: .7; cursor: wait }
[aria-invalid="true"] { border-color: #ac2020 }
[role="alert"] { margin: 4px 0 0 }
</style>
