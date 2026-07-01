import http from './index'

// 部门列表（树形）：GET /api/departments
export function getDeptTree() {
  return http.get('/api/departments')
}

// 获取单个部门：GET /api/departments/{id}
export function getDeptById(id: number) {
  return http.get('/api/departments/' + id)
}

// 创建部门：POST /api/departments
export function createDept(data: any) {
  return http.post('/api/departments', data)
}

// 更新部门：PUT /api/departments/{id}
export function updateDept(id: number, data: any) {
  return http.put('/api/departments/' + id, data)
}

// 删除部门：DELETE /api/departments/{id}
export function deleteDept(id: number) {
  return http.delete('/api/departments/' + id)
}
