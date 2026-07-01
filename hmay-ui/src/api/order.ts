import http from './index'

// 订单分页查询：GET /api/orders?pageIndex=1&pageSize=10&keyword=xxx&userId=xxx
export function getOrderPage(pageIndex: number, pageSize: number, keyword?: string, status?: number) {
  return http.get('/api/orders', { params: { pageIndex, pageSize, keyword, status } })
}

// 获取订单详情：GET /api/orders/{id}
export function getOrderById(id: number) {
  return http.get('/api/orders/' + id)
}

// 根据订单号查询：GET /api/orders/no/{orderNo}
export function getOrderByNo(orderNo: string) {
  return http.get('/api/orders/no/' + orderNo)
}

// 获取用户订单：GET /api/orders/user/{userId}
export function getOrdersByUser(userId: number) {
  return http.get('/api/orders/user/' + userId)
}

// 创建订单：POST /api/orders
export function createOrder(data: any) {
  return http.post('/api/orders', data)
}

// 更新订单状态：PUT /api/orders/{id}/status
export function updateOrderStatus(id: number, status: number, remark?: string) {
  return http.put('/api/orders/' + id + '/status', { status, remark })
}

// 删除订单：DELETE /api/orders/{id}
export function deleteOrder(id: number) {
  return http.delete('/api/orders/' + id)
}
