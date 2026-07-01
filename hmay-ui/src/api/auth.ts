import http from './index'

// 登录：POST /api/auth/login
export function login(data: { username: string; password: string }) {
  return http.post('/api/auth/login', data)
}

// 获取当前登录用户信息：GET /api/auth/userinfo
export function getUserInfo() {
  return http.get('/api/auth/userinfo')
}

// 获取当前用户菜单：GET /api/auth/menus
export function getUserMenus() {
  return http.get('/api/auth/menus')
}

// 获取当前用户权限：GET /api/auth/permissions
export function getUserPermissions() {
  return http.get('/api/auth/permissions')
}
