<script setup>
import { computed, ref, onMounted, onUnmounted } from 'vue'
import { Plus, Search } from '@lucide/vue'
import TicketTable from '../components/TicketTable.vue'
import { items, sites, notice } from '../ticketsStore.js'

import { canCreate } from '../services/auth.js'
import { getTickets } from '../api/tickets.js'

const screen = ref('loading')
const failure = ref('')
let active = true

async function loadTickets() {
  screen.value = 'loading'
  try {
    const result = await getTickets()
    if (!active) return
    items.value = result
    screen.value = result.length ? 'data' : 'empty'
  } catch (error) {
    failure.value = error.message
    screen.value = 'error'
  }
}

onMounted(loadTickets)
onUnmounted(() => { active = false; notice.value = '' })
function updateTicket(ticket) {
  items.value = items.value.map(item => item.id === ticket.id ? ticket : item)
  if (filter.value !== ticket.status) filter.value = ''
  notice.value = 'Заявка ' + ticket.number + ' обновлена.'
}

const query = ref('')
const filter = ref('')
const matching = computed(() => items.value.filter(item =>
  [item.number, item.title, item.siteId, item.siteName || sites[item.siteId]].join(' ')
    .toLowerCase().includes(query.value.trim().toLowerCase())
))
const visible = computed(() => matching.value.filter(item => !filter.value || item.status === filter.value))
const tabs = { '': 'Все', New: 'Новые', InProgress: 'В работе', Closed: 'Закрытые', Cancelled: 'Отменённые' }
</script>

<template>
  <section>
    <div class="heading">
      <h1>Заявки на ремонт</h1>
      <router-link v-if="canCreate" class="primary" to="/new"><Plus aria-hidden="true"/>Новая заявка</router-link>
    </div>
    <p v-if="notice" role="status">{{ notice }}</p>
    <div v-if="screen === 'loading'" class="panel empty" role="status">Загрузка…</div>
    <div v-else-if="screen === 'error'" class="panel empty">
      <p role="alert">{{ failure }}</p>
      <button type="button" @click="loadTickets">Повторить</button>
    </div>
    <div v-else-if="screen === 'empty'" class="panel empty" role="status">
      Записей пока нет. <span v-if="canCreate">Создайте первую заявку.</span>
    </div>
    <div v-else class="panel">
      <div class="tools">
        <div class="tabs" role="group" aria-label="Фильтр по статусу">
          <button v-for="(label, key) in tabs" :key="key" type="button"
            :aria-pressed="filter === key" @click="filter = key">
            {{ label }} <span>{{ key ? matching.filter(i => i.status === key).length : matching.length }}</span>
          </button>
        </div>
        <label class="search"><Search aria-hidden="true"/>
          <span class="sr">Поиск по номеру, теме или участку</span>
          <input v-model="query" type="search" placeholder="Номер, тема или участок">
        </label>
      </div>
      <TicketTable :items="visible" @updated="updateTicket" />
      <div v-if="!visible.length" class="empty">Заявок не найдено
        <button type="button" @click="query = filter = ''">Сбросить фильтры</button>
      </div>
    </div>
  </section>
</template>
