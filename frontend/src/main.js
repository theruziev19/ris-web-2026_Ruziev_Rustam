import { createApp } from 'vue'
import App from './App.vue'
import router from './router.js'
import './assets/style.css'

const app = createApp(App)
app.use(router)
app.directive('focus', { mounted: el => el.focus() })
app.mount('#app')
