import http from './index'

// 用户分页查询：GET /api/users?pageIndex=1&pageSize=10&keyword=xxx
export function getUserPage(pageIndex: number, pageSize: number, keyword?: string, deptId?: number) {
  return http.get('/api/users', { params: { pageIndex, pageSize, keyword, departmentId: deptId } })
}

// 获取单个用户：GET /api/users/{id}
export function getUserById(id: number) {
  return http.get('/api/users/' + id)
}

// 创建用户：POST /api/users
export function createUser(data: any) {
  return http.post('/api/users', data)
}

// 更新用户：PUT /api/users/{id}
export function updateUser(id: number, data: any) {
  return http.put('/api/users/' + id, data)
}

// 删除用户：DELETE /api/users/{id}
export function deleteUser(id: number) {
  return http.delete('/api/users/' + id)
}

// 切换用户状态（通过更新接口实现）：PUT /api/users/{id}
export function toggleUserStatus(id: number, status: number) {
  return http.put('/api/users/' + id, { status })
}
