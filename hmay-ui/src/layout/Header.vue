<template>
  <header class="h-14 bg-white border-b border-gray-200 flex items-center justify-between px-5 shadow-sm flex-shrink-0">
    <div class="flex items-center gap-3">
      <button @click="$emit('toggle')" class="text-gray-500 hover:text-[#233948] hover:bg-gray-100 p-1.5 w-8 h-8 flex items-center justify-center rounded transition">
        <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16"/>
        </svg>
      </button>
      <!-- Breadcrumb -->
      <nav class="flex items-center text-sm">
        <template v-for="(item,idx) in breadcrumbs" :key="idx">
          <span v-if="idx>0" class="mx-1.5 text-gray-300">/</span>
          <span :class="idx===breadcrumbs.length-1?'text-[#233948] font-medium':'text-gray-500'">{{item}}</span>
        </template>
      </nav>
    </div>
    <div class="flex items-center gap-1 text-sm">
      <button class="text-gray-500 hover:text-[#233948] hover:bg-gray-100 p-2 rounded transition relative" title="搜索">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"/>
        </svg>
      </button>
      <button class="text-gray-500 hover:text-[#233948] hover:bg-gray-100 p-2 rounded transition relative" title="通知">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9"/>
        </svg>
        <span class="absolute top-1 right-1.5 w-1.5 h-1.5 bg-red-500 rounded-full"></span>
      </button>
      <div class="w-px h-5 bg-gray-200 mx-2"></div>
      <div class="flex items-center gap-2 px-2 py-1 rounded hover:bg-gray-100 cursor-pointer transition">
        <div class="w-7 h-7 rounded-full bg-gradient-to-br from-[#4d6b80] to-[#233948] flex items-center justify-center text-white text-xs font-medium">{{ avatarLetter }}</div>
        <span class="text-gray-700">{{ displayName }}</span>
        <svg class="w-3 h-3 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7"/>
        </svg>
      </div>
      <button @click="logout" class="text-gray-500 hover:text-red-500 hover:bg-gray-100 p-2 rounded transition ml-1" title="退出">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1"/>
        </svg>
      </button>
    </div>
  </header>
</template>

<script setup lang="ts">
import {computed} from 'vue'
import {useRoute} from 'vue-router'
import {useAuthStore} from '../stores/auth'
import {useRouter} from 'vue-router'
defineEmits(['toggle'])
const route=useRoute()
const store=useAuthStore();const router=useRouter()
const displayName=computed(()=>store.user?.nickname||store.user?.username||'用户')
const avatarLetter=computed(()=>(displayName.value||'U').charAt(0).toUpperCase())
const breadcrumbs=computed(()=>{
  const map:{[k:string]:string[]}={
    '/workbench':['工作台'],
    '/biz/order':['工作台','业务管理','订单管理'],
    '/biz/aichat':['工作台','业务管理','AI智能客服'],
    '/system/user':['工作台','系统管理','账号管理'],
    '/system/role':['工作台','系统管理','角色管理'],
    '/system/dept':['工作台','系统管理','机构管理'],
    '/system/menu':['工作台','系统管理','菜单管理'],
    '/system/dict':['工作台','系统管理','字典管理'],
    '/system/position':['工作台','系统管理','职位管理'],
    '/profile':['个人中心'],
    '/notice':['通知公告'],
    '/dev':['二次开发'],
    '/log':['日志管理'],
    '/help':['帮助文档']
  }
  return map[route.path]||['工作台']
})
function logout(){store.logout();router.push('/login')}
</script>
