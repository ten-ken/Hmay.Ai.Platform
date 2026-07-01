import http from './index'

// 菜单树：GET /api/menus/tree
export function getMenuTree() {
  return http.get('/api/menus/tree')
}

// 获取用户菜单：GET /api/menus/user/{userId}
export function getUserMenuTree(userId: number) {
  return http.get('/api/menus/user/' + userId)
}

// 获取单个菜单：GET /api/menus/{id}
export function getMenuById(id: number) {
  return http.get('/api/menus/' + id)
}

// 创建菜单：POST /api/menus
export function createMenu(data: any) {
  return http.post('/api/menus', data)
}

// 更新菜单：PUT /api/menus/{id}
export function updateMenu(id: number, data: any) {
  return http.put('/api/menus/' + id, data)
}

// 删除菜单：DELETE /api/menus/{id}
export function deleteMenu(id: number) {
  return http.delete('/api/menus/' + id)
}
