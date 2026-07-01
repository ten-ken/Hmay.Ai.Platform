import http from './index'

// AI 客服对话：POST /api/chat
export function chat(message: string, userId?: string, conversationId?: string) {
  return http.post('/api/chat', { message, userId, conversationId })
}

// AI 服务健康检查：GET /api/chat/health
export function chatHealth() {
  return http.get('/api/chat/health')
}
