import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import LoginView from './views/LoginView.vue'
import MockLogin from './pages/Login.vue'
import { account, canCreate, mockMode, restoreSession } from './services/auth.js'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: TicketList },
    { path: '/new', component: TicketNew },
    { path: '/login', component: mockMode ? MockLogin : LoginView }
  ],
  scrollBehavior: () => ({ top: 0 })
})

router.beforeEach(async to => {
  if (mockMode) return
  if (to.path === '/login') return account.value ? '/' : true
  if (!account.value) {
    try { await restoreSession() }
    catch { return '/login' }
  }
  if (!account.value) return '/login'
  if (to.path === '/new' && !canCreate.value) return '/'
})

export default router
