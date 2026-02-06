import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './router'
import { useAuthStore } from './stores/auth'
import './styles/main.scss'

const app = createApp(App)
const pinia = createPinia()

app.use(pinia)

// Initialize auth store from localStorage before mounting
const authStore = useAuthStore()
authStore.initializeAuth()

app.use(router)
app.mount('#app')
