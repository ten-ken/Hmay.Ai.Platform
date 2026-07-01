import { defineStore } from 'pinia'
import { login as loginApi } from '../api/auth'
import { getUserInfo } from '../api/auth'
import { ref, computed } from 'vue'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('token') || '')
  const user = ref<any>(null)
  const permissions = ref<string[]>([])
  const logoutReason = ref('')
  const isLoggedIn = computed(() => !!token.value)

  // 登录：后端返回 { code:200, data: { token, user, ... } }
  async function login(username: string, password: string) {
    const r: any = await loginApi({ username, password })
    if (r.code === 200 && r.data) {
      token.value = r.data.token
      localStorage.setItem('token', r.data.token)
      // 登录响应中已包含 user 信息
      if (r.data.user) {
        user.value = r.data.user
        permissions.value = r.data.user.permissions || []
      } else {
        await loadUserInfo()
      }
    }
    return r
  }

  // 加载用户信息：后端返回 { code:200, data: UserInfoDto }
  async function loadUserInfo() {
    try {
      const r: any = await getUserInfo()
      if (r.code === 200 && r.data) {
        user.value = r.data
        permissions.value = r.data.permissions || []
      }
    } catch (e) {
      console.warn('[auth] loadUserInfo failed:', e)
    }
  }

  function logout(reason?: string) {
    token.value = ''
    user.value = null
    permissions.value = []
    localStorage.removeItem('token')
    if (reason) logoutReason.value = reason
  }

  function clearLogoutReason() { logoutReason.value = '' }

  return { token, user, permissions, isLoggedIn, login, logout, logoutReason, clearLogoutReason, loadUserInfo }
})
