import http from './index'

// 字典列表（全量）：GET /api/dictionaries
export function getDictTypePage(pageIndex: number, pageSize: number, keyword?: string) {
  return http.get('/api/dictionaries', { params: { pageIndex, pageSize, keyword } })
}

// 按字典编码获取字典项：GET /api/dictionaries/code/{code}
export function getDictData(dictCode: string) {
  return http.get('/api/dictionaries/code/' + dictCode)
}

// 获取全部字典：GET /api/dictionaries
export function getAllDicts() {
  return http.get('/api/dictionaries')
}

// 创建字典项：POST /api/dictionaries
export function createDictType(data: any) {
  return http.post('/api/dictionaries', data)
}

// 更新字典项：PUT /api/dictionaries/{id}
export function updateDictType(id: number, data: any) {
  return http.put('/api/dictionaries/' + id, data)
}

// 删除字典项：DELETE /api/dictionaries/{id}
export function deleteDictType(id: number) {
  return http.delete('/api/dictionaries/' + id)
}

// 兼容旧命名
export const createDictData = createDictType
