<template>
  <div class="bg-white rounded-lg shadow-sm p-4 h-full flex flex-col">
    <!-- Header -->
    <div class="flex items-center justify-between mb-4 pb-3 border-b border-gray-100">
      <div>
        <h3 class="text-base font-semibold text-[#233948]">AI 智能客服</h3>
        <p class="text-xs text-gray-400 mt-0.5">基于 Microsoft Agent Framework，可查询订单状态</p>
      </div>
      <button @click="clearHistory" class="text-xs text-gray-500 hover:text-red-500 border border-gray-300 hover:border-red-300 px-3 py-1 rounded transition">清空对话</button>
    </div>

    <!-- Messages -->
    <div ref="msgBox" class="flex-1 overflow-y-auto space-y-4 pr-2" style="min-height:400px">
      <div v-if="!messages.length" class="h-full flex flex-col items-center justify-center text-gray-400">
        <div class="text-5xl mb-3">🤖</div>
        <p class="text-sm">你好！我是 Hmay 智能客服，可以帮你查询订单状态。</p>
        <p class="text-xs mt-2 text-gray-400">试试问："我的订单号是 ORD202406010001，现在是什么状态？"</p>
      </div>
      <div v-for="(m,idx) in messages" :key="idx" class="flex" :class="m.role==='user'?'justify-end':'justify-start'">
        <div class="max-w-[75%]">
          <div :class="m.role==='user'?'bg-gradient-to-b from-[#3d5567] to-[#233948] text-white':'bg-gray-100 text-gray-800'"
               class="rounded-lg px-4 py-2.5 text-sm whitespace-pre-wrap break-words shadow-sm">{{ m.content }}</div>
          <div v-if="m.tools && m.tools.length" class="mt-1 text-xs text-gray-400 px-1">
            🔧 调用工具: {{ m.tools.join(', ') }}
          </div>
        </div>
      </div>
      <div v-if="loading" class="flex justify-start">
        <div class="bg-gray-100 rounded-lg px-4 py-2.5 text-sm text-gray-500">
          <span class="inline-flex gap-1">
            <span class="w-2 h-2 bg-gray-400 rounded-full animate-bounce" style="animation-delay:0ms"></span>
            <span class="w-2 h-2 bg-gray-400 rounded-full animate-bounce" style="animation-delay:150ms"></span>
            <span class="w-2 h-2 bg-gray-400 rounded-full animate-bounce" style="animation-delay:300ms"></span>
          </span>
        </div>
      </div>
    </div>

    <!-- Input -->
    <div class="mt-4 flex gap-2">
      <input v-model="input" @keyup.enter="send" :disabled="loading"
             placeholder="输入您的问题，按 Enter 发送..."
             class="flex-1 border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition disabled:bg-gray-50"/>
      <button @click="send" :disabled="loading || !input.trim()"
              class="bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-5 py-2 rounded-md shadow-sm transition active:scale-95 disabled:opacity-50 disabled:cursor-not-allowed">发送</button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, nextTick } from 'vue'
import { chat } from '../../api/chat'
import { useAuthStore } from '../../stores/auth'

const auth = useAuthStore()
const messages = ref<{ role: 'user' | 'ai'; content: string; tools?: string[] }[]>([])
const input = ref('')
const loading = ref(false)
const msgBox = ref<HTMLElement | null>(null)
const conversationId = ref('')

async function send() {
  const text = input.value.trim()
  if (!text || loading.value) return
  messages.value.push({ role: 'user', content: text })
  input.value = ''
  loading.value = true
  await scrollToBottom()
  try {
    const userId = auth.user?.id?.toString() || ''
    const r: any = await chat(text, userId, conversationId.value)
    if (r.code === 200 && r.data) {
      messages.value.push({
        role: 'ai',
        content: r.data.reply || '(空回复)',
        tools: r.data.toolsCalled || []
      })
      if (r.data.conversationId) conversationId.value = r.data.conversationId
    } else {
      messages.value.push({ role: 'ai', content: '抱歉，服务异常：' + (r.message || '未知错误') })
    }
  } catch (e: any) {
    const msg = e?.response?.data?.message || e?.message || '网络错误'
    messages.value.push({ role: 'ai', content: '抱歉，处理您的请求时出现问题：' + msg + '。请确认 AIChat 服务和网关已启动。' })
  } finally {
    loading.value = false
    await scrollToBottom()
  }
}

function clearHistory() {
  messages.value = []
  conversationId.value = ''
}

async function scrollToBottom() {
  await nextTick()
  if (msgBox.value) msgBox.value.scrollTop = msgBox.value.scrollHeight
}
</script>
