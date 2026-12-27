<script setup>
import { computed, ref, onUnmounted } from 'vue'
import { Plus, Search } from '@lucide/vue'
import TicketTable from '../components/TicketTable.vue'
import { items, sites, notice } from '../ticketsStore.js'

onUnmounted(() => { notice.value = '' })
const query = ref('')
const filter = ref('')
const matching = computed(() => items.value.filter(item =>
  [item.number, item.title, item.siteId, sites[item.siteId]].join(' ')
    .toLowerCase().includes(query.value.trim().toLowerCase())
))
const visible = computed(() => matching.value.filter(item => !filter.value || item.status === filter.value))
const tabs = { '': 'Все', New: 'Новые', InProgress: 'В работе', Closed: 'Закрытые', Cancelled: 'Отменённые' }
</script>

<template>
  <section>
    <div class="heading">
      <h1>Заявки на ремонт</h1>
      <router-link class="primary" to="/new"><Plus aria-hidden="true"/>Новая заявка</router-link>
    </div>
    <p v-if="notice" role="status">{{ notice }}</p>
    <div class="panel">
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
      <TicketTable :items="visible" />
      <div v-if="!visible.length" class="empty">Заявок не найдено
        <button type="button" @click="query = filter = ''">Сбросить фильтры</button>
      </div>
    </div>
  </section>
</template>
