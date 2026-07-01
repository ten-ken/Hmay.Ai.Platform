import http from './index'

// 角色分页查询：GET /api/roles?pageIndex=1&pageSize=10&keyword=xxx
export function getRolePage(pageIndex: number, pageSize: number, keyword?: string) {
  return http.get('/api/roles', { params: { pageIndex, pageSize, keyword } })
}

// 获取单个角色：GET /api/roles/{id}
export function getRoleById(id: number) {
  return http.get('/api/roles/' + id)
}

// 创建角色：POST /api/roles
export function createRole(data: any) {
  return http.post('/api/roles', data)
}

// 更新角色：PUT /api/roles/{id}
export function updateRole(id: number, data: any) {
  return http.put('/api/roles/' + id, data)
}

// 删除角色：DELETE /api/roles/{id}
export function deleteRole(id: number) {
  return http.delete('/api/roles/' + id)
}

// 角色用户列表（后端暂未实现，预留接口）
export function getRoleUsers(id: number) {
  return http.get('/api/roles/' + id + '/users')
}

// 分配角色用户（后端暂未实现，预留接口）
export function assignRoleUsers(id: number, userIds: number[]) {
  return http.put('/api/roles/' + id + '/users', userIds)
}
