import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './router'
import { vPermission } from './utils/permission'
import './style.css'

const app = createApp(App)
app.directive('permission', vPermission)
app.use(createPinia()).use(router).mount('#app')
