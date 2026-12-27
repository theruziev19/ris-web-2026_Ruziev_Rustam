<script setup>
import TicketDetails from './TicketDetails.vue'
import { ref } from 'vue'
import { ChevronRight } from '@lucide/vue'
import { sites, statuses } from '../ticketsStore.js'

defineEmits(['updated'])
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
        <td>{{ item.number }}<small class="row-id">ID {{ item.id }}</small></td>
        <td><button type="button" :aria-expanded="expanded === item.id"
          @click="expanded = expanded === item.id ? null : item.id">
          <ChevronRight aria-hidden="true"/>{{ item.title }}
        </button></td>
        <td>№ {{ item.siteId }} · {{ item.siteName || sites[item.siteId] }}</td>
        <td><span class="badge" :class="item.status">{{ statuses[item.status] }}</span></td>
      </tr>
      <tr v-if="expanded === item.id"><td class="detail" colspan="4">
        <TicketDetails :ticket="item" @updated="$emit('updated', $event)" />
      </td></tr>
    </tbody>
  </table>
</template>

<style scoped>
.row-id { display:block; font-size:12px; margin-top:2px }
td.detail { padding:0; white-space:normal }
@media (max-width:760px) {
  .row-id { display:inline; margin-left:8px }
  tr:has(.detail) { padding:0 }
}
</style>
