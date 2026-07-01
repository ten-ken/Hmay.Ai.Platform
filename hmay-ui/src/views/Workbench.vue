<template>
  <div class="space-y-4">
    <!-- Welcome banner -->
    <div class="bg-gradient-to-r from-[#233948] to-[#3d5567] text-white rounded-lg p-6 shadow-md relative overflow-hidden">
      <div class="absolute -top-8 -right-8 w-40 h-40 rounded-full bg-white/10"></div>
      <div class="absolute -bottom-12 -right-4 w-32 h-32 rounded-full bg-white/5"></div>
      <div class="relative z-10">
        <h2 class="text-xl font-semibold mb-1">欢迎使用 HMay 后台管理系统</h2>
        <p class="text-sm text-white/80">今天是 {{ today }}，祝您工作顺利！</p>
      </div>
    </div>

    <!-- Stat cards -->
    <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
      <div v-for="card in stats" :key="card.title" class="bg-white rounded-lg shadow-sm p-5 flex items-center gap-4 hover:shadow-md transition">
        <div :class="card.iconBg" class="w-12 h-12 rounded-lg flex items-center justify-center text-2xl flex-shrink-0">{{ card.icon }}</div>
        <div class="min-w-0">
          <div class="text-2xl font-bold text-gray-800">{{ card.value }}</div>
          <div class="text-xs text-gray-500">{{ card.title }}</div>
        </div>
      </div>
    </div>

    <!-- Quick links -->
    <div class="bg-white rounded-lg shadow-sm p-5">
      <h3 class="text-base font-semibold text-[#233948] mb-4 flex items-center gap-2">
        <span class="w-1 h-4 bg-[#233948] rounded"></span>快捷入口
      </h3>
      <div class="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-6 gap-3">
        <router-link v-for="q in quickLinks" :key="q.path" :to="q.path"
          class="flex flex-col items-center gap-2 p-4 rounded-lg border border-gray-200 hover:border-[#233948] hover:bg-gray-50 hover:shadow-sm transition group">
          <span class="text-2xl group-hover:scale-110 transition-transform">{{ q.icon }}</span>
          <span class="text-xs text-gray-600 group-hover:text-[#233948]">{{ q.label }}</span>
        </router-link>
      </div>
    </div>

    <!-- Recent activity & System info -->
    <div class="grid grid-cols-1 lg:grid-cols-2 gap-4">
      <div class="bg-white rounded-lg shadow-sm p-5">
        <h3 class="text-base font-semibold text-[#233948] mb-4 flex items-center gap-2">
          <span class="w-1 h-4 bg-[#233948] rounded"></span>系统信息
        </h3>
        <ul class="space-y-3">
          <li v-for="info in sysInfo" :key="info.label" class="flex justify-between text-sm">
            <span class="text-gray-500">{{ info.label }}</span>
            <span class="text-gray-800 font-medium">{{ info.value }}</span>
          </li>
        </ul>
      </div>
      <div class="bg-white rounded-lg shadow-sm p-5">
        <h3 class="text-base font-semibold text-[#233948] mb-4 flex items-center gap-2">
          <span class="w-1 h-4 bg-[#233948] rounded"></span>最近动态
        </h3>
        <ul class="space-y-3">
          <li v-for="(act, idx) in activities" :key="idx" class="flex items-start gap-3 text-sm">
            <span class="w-2 h-2 rounded-full bg-[#233948] mt-1.5 flex-shrink-0"></span>
            <div class="flex-1 min-w-0">
              <div class="text-gray-800">{{ act.text }}</div>
              <div class="text-xs text-gray-400 mt-0.5">{{ act.time }}</div>
            </div>
          </li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'

const today = new Date().toLocaleDateString('zh-CN', { year: 'numeric', month: 'long', day: 'numeric', weekday: 'long' })

const stats = [
  { title: '用户总数', value: '128', icon: '👥', iconBg: 'bg-blue-50' },
  { title: '角色数量', value: '8', icon: '🔐', iconBg: 'bg-green-50' },
  { title: '机构数量', value: '12', icon: '🏢', iconBg: 'bg-orange-50' },
  { title: '今日访问', value: '1,024', icon: '📊', iconBg: 'bg-pink-50' }
]

const quickLinks = [
  { path: '/biz/order', label: '订单管理', icon: '📦' },
  { path: '/biz/aichat', label: 'AI智能客服', icon: '🤖' },
  { path: '/system/user', label: '账号管理', icon: '👤' },
  { path: '/system/role', label: '角色管理', icon: '🔐' },
  { path: '/system/dept', label: '机构管理', icon: '🏢' },
  { path: '/system/menu', label: '菜单管理', icon: '📋' },
  { path: '/system/dict', label: '字典管理', icon: '📚' },
  { path: '/profile', label: '个人中心', icon: '🙋' }
]

const sysInfo = [
  { label: '系统版本', value: 'v1.0.0' },
  { label: '运行环境', value: 'Vue 3 + Vite + Tailwind' },
  { label: '服务器状态', value: '运行中' },
  { label: '数据库状态', value: '已连接' },
  { label: '缓存状态', value: '正常' }
]

const activities = [
  { text: '管理员 superadmin 登录系统', time: '2 分钟前' },
  { text: '新增用户 zhangsan', time: '15 分钟前' },
  { text: '修改角色权限 系统管理员', time: '1 小时前' },
  { text: '更新机构信息 研发部', time: '3 小时前' },
  { text: '系统数据备份完成', time: '今天 09:00' }
]
</script>
