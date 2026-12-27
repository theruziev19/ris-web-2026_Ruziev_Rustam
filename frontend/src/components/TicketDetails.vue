<script setup>
import { computed, onMounted, ref } from 'vue'
import { Play, UserCheck } from '@lucide/vue'
import { account } from '../services/auth.js'
import { getEngineers, assignEngineer, startRepair } from '../api/tickets.js'

const props = defineProps({ ticket: { type: Object, required: true } })
const emit = defineEmits(['updated'])
const engineers = ref([])
const selected = ref(props.ticket.assigneeUserId ?? '')
const busy = ref(false)
const failure = ref('')
const canAssign = computed(() => account.value?.role === 'Dispatcher'
  && ['New', 'InProgress'].includes(props.ticket.status))
const canStart = computed(() => account.value?.role === 'Engineer'
  && props.ticket.assigneeUserId === account.value.id && props.ticket.status === 'New')
const formatDate = value => new Date(value).toLocaleString('ru-RU', {
  dateStyle: 'short', timeStyle: 'short'
})

async function loadEngineers() {
  if (!canAssign.value) return
  busy.value = true
  failure.value = ''
  try {
    engineers.value = await getEngineers()
  } catch (error) {
    failure.value = error.message
  } finally {
    busy.value = false
  }
}
onMounted(loadEngineers)

async function save() {
  if (busy.value || (!canStart.value && !canAssign.value)) return
  busy.value = true
  failure.value = ''
  try {
    const updated = canAssign.value
      ? await assignEngineer(props.ticket.id, selected.value)
      : await startRepair(props.ticket.id)
    emit('updated', updated)
  } catch (error) {
    failure.value = error.message
  } finally {
    busy.value = false
  }
}
</script>

<template>
  <div class="details">
    <div>
      <p class="description">{{ ticket.description }}</p>
      <dl>
        <div v-if="ticket.createdAt"><dt>Создана</dt><dd>{{ formatDate(ticket.createdAt) }}</dd></div>
        <div><dt>Инженер</dt><dd>{{ ticket.assigneeName || 'Не назначен' }}</dd></div>
        <div v-if="ticket.startedAt"><dt>Начало работ</dt><dd>{{ formatDate(ticket.startedAt) }}</dd></div>
      </dl>
      <p v-if="ticket.cancellationReason">Причина отмены — {{ ticket.cancellationReason }}</p>
    </div>
    <div v-if="canAssign || canStart" class="actions">
      <form v-if="canAssign && engineers.length" @submit.prevent="save">
        <label :for="'assignee-' + ticket.id">Исполнитель</label>
        <select :id="'assignee-' + ticket.id" v-model="selected" required :disabled="busy">
          <option value="" disabled>Выберите инженера</option>
          <option v-for="person in engineers" :key="person.id" :value="person.id">{{ person.name }}</option>
        </select>
        <button class="primary" :disabled="busy || !selected || selected === ticket.assigneeUserId">
          <UserCheck aria-hidden="true"/>{{ busy ? 'Сохранение…' : ticket.assigneeUserId ? 'Заменить' : 'Назначить' }}
        </button>
      </form>
      <template v-else-if="canAssign">
        <span v-if="busy" role="status">Загрузка инженеров…</span>
        <button v-else-if="failure" type="button" @click="loadEngineers">Повторить загрузку</button>
        <span v-else>Нет доступных инженеров</span>
      </template>
      <button v-else type="button" class="primary" :disabled="busy" @click="save">
        <Play aria-hidden="true"/>{{ busy ? 'Сохранение…' : 'Взять в работу' }}
      </button>
      <p v-if="failure" role="alert">{{ failure }}</p>
    </div>
  </div>
</template>

<style scoped>
.details { display:flex; align-items:center; justify-content:space-between; gap:24px;
  padding:22px 24px; border-left:3px solid var(--accent); color:#152e3b }
.description { white-space:pre-wrap; margin:0; color:inherit; font-size:15px }
dl { display:flex; flex-wrap:wrap; gap:12px 28px; margin:14px 0 0 }
dt,label { font-size:13px; color:var(--muted) }
dd { margin:2px 0 0; font-weight:550 }
.actions { flex:none }
form { display:grid; grid-template-columns: minmax(200px,1fr) auto; gap:6px 10px; padding:0 }
label { grid-column:1/-1; margin:0 }
button.primary { color:white; justify-content:center; width:auto; margin:0; padding:10px 16px }
button.primary svg { color:inherit }
button.primary:disabled { background:#516d71; cursor:not-allowed }
@media(max-width:900px) {
  .details { display:block; padding:18px }
  .actions { margin-top:18px }
}
@media(max-width:540px) {
  form { grid-template-columns:1fr; gap:8px }
  button.primary { width:100% }
  select { font-size:16px }
}
</style>
