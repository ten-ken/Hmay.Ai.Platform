import axios from 'axios'
import { useAuthStore } from '../stores/auth'
import router from '../router'

// 统一通过网关访问后端，默认 baseURL 为空（同源），由 vite 代理转发到网关 8000
// 生产环境可通过 VITE_API_BASE 指定网关地址，如 http://api.example.com
const http = axios.create({
  baseURL: import.meta.env.VITE_API_BASE || '',
  timeout: 30000
})

// 请求拦截：附加 JWT Token
http.interceptors.request.use(c => {
  const store = useAuthStore()
  if (store.token) c.headers.Authorization = 'Bearer ' + store.token
  return c
})

// 响应拦截：统一处理后端 ApiResult 结构与 401 跳转
http.interceptors.response.use(
  r => r.data,
  r => {
    if (r.response?.status === 401) {
      const store = useAuthStore()
      // 避免在登录页重复跳转
      if (router.currentRoute.value.path !== '/login') {
        store.logout('登录已过期，请重新登录')
        router.push('/login')
      }
    }
    return Promise.reject(r)
  }
)

export default http
