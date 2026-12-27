<script setup>
import { computed, ref } from 'vue'
import { ClipboardList, LogIn, Plus, Search, ArrowLeft, ChevronRight } from '@lucide/vue'

const screen = ref('list')
const vFocus = { mounted: el => el.focus() }
const sites = { 2: 'Водозабор', 4: 'Охлаждение', 7: 'Машинный зал' }
const statuses = {
  New: 'Новая', InProgress: 'В работе', Closed: 'Закрыта', Cancelled: 'Отменена'
}
let nextNumber = 105
const items = ref([
  { id: 42, number: 'НР-0104', title: 'Вибрация насоса Н-4', siteId: 7, status: 'New',
    description: 'При пуске слышен стук со стороны привода.' },
  { id: 41, number: 'НР-0103', title: 'Течь торцевого уплотнения Н-2', siteId: 2, status: 'InProgress',
    description: 'После запуска под валом собирается вода.' },
  { id: 40, number: 'НР-0102', title: 'Перегрев подшипника Н-8', siteId: 4, status: 'InProgress',
    description: 'Корпус нагревается через десять минут после запуска.' },
  { id: 39, number: 'НР-0101', title: 'Падение давления на выходе Н-1', siteId: 2, status: 'New',
    description: 'Манометр показывает 2 бара при обычных 3,5.' },
  { id: 38, number: 'НР-0100', title: 'Замена муфты насоса Н-5', siteId: 7, status: 'Closed',
    description: 'На упругом элементе муфты обнаружены трещины.' },
  { id: 37, number: 'НР-0099', title: 'Повторный осмотр Н-5', siteId: 7, status: 'Cancelled',
    description: 'Осмотр уже выполнен при замене муфты.' }
])
const query = ref('')
const filter = ref('')
const expanded = ref(null)
const notice = ref('')
const matching = computed(() => items.value.filter(item =>
  [item.number, item.title, item.siteId, sites[item.siteId]].join(' ')
    .toLowerCase().includes(query.value.trim().toLowerCase())
))
const visible = computed(() => matching.value.filter(item => !filter.value || item.status === filter.value))
const tabs = { '': 'Все', New: 'Новые', InProgress: 'В работе', Closed: 'Закрытые', Cancelled: 'Отменённые' }

function navigate(to) {
  notice.value = ''
  screen.value = to
  expanded.value = null
}

function createRequest(event) {
  const values = new FormData(event.target)
  const title = values.get('title').trim()
  const description = values.get('description').trim()
  if (title.length < 5 || description.length < 10) {
    notice.value = 'Введите минимум 5 символов в теме и 10 в описании без пробелов по краям.'
    event.target.elements[title.length < 5 ? 'title' : 'description'].focus()
    return
  }
  const number = 'НР-' + String(nextNumber++).padStart(4, '0')
  items.value.unshift({ id: items.value[0].id + 1, number, title,
    description, siteId: Number(values.get('siteId')), status: 'New' })
  filter.value = query.value = ''
  navigate('list')
  notice.value = 'Заявка ' + number + ' добавлена в журнал до перезагрузки страницы.'
}

function demoLogin(event) {
  event.target.reset()
  navigate('list')
  notice.value = 'Открыт учебный журнал. Проверка учётной записи отключена.'
}
</script>

<template>
  <header>
    <nav aria-label="Основная навигация">
      <div class="brand"><img src="/pump.svg" alt="" width="40" height="40">
        <div>Казань-1<small>Насосная станция № 1</small></div>
      </div>
      <button type="button" :aria-current="screen === 'list' ? 'page' : null" @click="navigate('list')">
        <ClipboardList aria-hidden="true"/>Заявки
      </button>
      <button type="button" :aria-current="screen === 'new' ? 'page' : null" @click="navigate('new')">
        <Plus aria-hidden="true"/>Создать
      </button>
      <button type="button" :aria-current="screen === 'login' ? 'page' : null" @click="navigate('login')">
        <LogIn aria-hidden="true"/>Вход
      </button>
    </nav>
  </header>

  <main>
    <section v-if="screen === 'list'">
      <div class="heading">
        <h1>Заявки на ремонт</h1>
        <button class="primary" type="button" @click="navigate('new')"><Plus aria-hidden="true"/>Новая заявка</button>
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
        <table aria-label="Заявки на ремонт насосов">
          <thead><tr><th>Номер</th><th>Тема</th><th>Участок</th><th>Статус</th></tr></thead>
          <tbody v-for="item in visible" :key="item.id">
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
        <div v-if="!visible.length" class="empty">Заявок не найдено
          <button type="button" @click="query = filter = ''">Сбросить фильтры</button>
        </div>
      </div>
    </section>

    <section v-else class="editor" :class="{ login: screen === 'login' }">
      <button class="back" type="button" @click="navigate('list')"><ArrowLeft aria-hidden="true"/>К заявкам</button>
      <form v-if="screen === 'new'" class="panel" @submit.prevent="createRequest">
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
        <p v-if="notice" role="alert">{{ notice }}</p>
        <p>Заявка останется в журнале до перезагрузки страницы.</p>
        <button class="primary" type="submit">Создать заявку</button>
      </form>
      <form v-else class="panel" @submit.prevent="demoLogin">
        <h1>Вход в систему</h1>
        <p>Учебная форма. Используйте вымышленные данные. Логин и пароль никуда не отправляются.</p>
        <label for="login">Логин</label>
        <input v-focus id="login" name="login" autocomplete="username" required>
        <label for="password">Пароль</label>
        <input id="password" type="password" name="password" autocomplete="current-password" required>
        <button class="primary" type="submit">Войти</button>
      </form>
    </section>
  </main>
</template>
