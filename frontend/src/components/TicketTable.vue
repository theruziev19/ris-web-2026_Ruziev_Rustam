<script setup>
import { ref } from 'vue'
import { ChevronRight } from '@lucide/vue'
import { sites, statuses } from '../ticketsStore.js'

defineProps({
  items: { type: Array, required: true }
})
const expanded = ref(null)
</script>

<template>
  <table aria-label="Заявки на ремонт насосов">
    <thead><tr><th>Номер</th><th>Тема</th><th>Участок</th><th>Статус</th></tr></thead>
    <tbody v-for="item in items" :key="item.id">
      <tr>
        <td>{{ item.number }}</td>
        <td><button type="button" :aria-expanded="expanded === item.id"
          @click="expanded = expanded === item.id ? null : item.id">
          <ChevronRight aria-hidden="true"/>{{ item.title }}
        </button></td>
        <td>№ {{ item.siteId }} · {{ sites[item.siteId] }}</td>
        <td><span class="badge" :class="item.status">{{ statuses[item.status] }}</span></td>
      </tr>
      <tr v-if="expanded === item.id"><td class="detail" colspan="4">{{ item.description }}</td></tr>
    </tbody>
  </table>
</template>
