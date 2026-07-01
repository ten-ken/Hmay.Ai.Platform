<template>
  <aside :class="collapsed?'w-16':'w-56'" class="bg-[#1f2d38] text-white flex flex-col transition-all duration-200 flex-shrink-0">
    <!-- Logo -->
    <div class="h-14 flex items-center px-4 border-b border-white/10 flex-shrink-0">
      <div class="w-8 h-8 rounded-md bg-gradient-to-br from-[#4d6b80] to-[#233948] flex items-center justify-center font-bold text-sm flex-shrink-0 shadow-md">H</div>
      <transition name="fade">
        <span v-if="!collapsed" class="font-bold text-sm tracking-wide ml-2.5 whitespace-nowrap">HMay后台管理</span>
      </transition>
    </div>
    <!-- Menu -->
    <nav class="flex-1 overflow-y-auto py-2.5">
      <template v-for="m in appStore.sidebarMenus" :key="m.path||m.label">
        <!-- Group with children -->
        <div v-if="m.children" class="mb-0.5">
          <div @click="toggleGroup(m.label)"
            class="flex items-center gap-3 mx-2 px-2.5 py-2 text-sm text-slate-300 hover:bg-white/5 hover:text-white rounded cursor-pointer transition group">
            <span class="w-4 h-4 flex-shrink-0 flex items-center justify-center" v-html="m.icon"></span>
            <span v-if="!collapsed" class="flex-1">{{m.label}}</span>
            <svg v-if="!collapsed" class="w-3 h-3 text-slate-500 transition-transform" :class="expandedGroups.has(m.label)?'rotate-90':''" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M9 5l7 7-7 7"/>
            </svg>
          </div>
          <transition name="submenu">
            <div v-if="!collapsed && expandedGroups.has(m.label)" class="mt-0.5">
              <router-link v-for="c in m.children" :key="c.path" :to="c.path"
                :class="isActive(c.path)?'bg-[#233948] text-white':'text-slate-400 hover:text-white hover:bg-white/5'"
                class="flex items-center gap-3 mx-2 px-2.5 py-2 pl-9 text-sm rounded transition relative">
                <span v-if="isActive(c.path)" class="absolute left-0 top-1/2 -translate-y-1/2 w-1 h-5 bg-[#6d889b] rounded-r"></span>
                <span class="w-4 h-4 flex-shrink-0 flex items-center justify-center" v-html="c.icon"></span>
                <span>{{c.label}}</span>
              </router-link>
            </div>
          </transition>
        </div>
        <!-- Single item -->
        <router-link v-else :to="m.path"
          :class="isActive(m.path)?'bg-[#233948] text-white':'text-slate-300 hover:bg-white/5 hover:text-white'"
          class="flex items-center gap-3 mx-2 px-2.5 py-2 mb-0.5 text-sm rounded transition relative">
          <span v-if="isActive(m.path)" class="absolute left-0 top-1/2 -translate-y-1/2 w-1 h-5 bg-[#6d889b] rounded-r"></span>
          <span class="w-4 h-4 flex-shrink-0 flex items-center justify-center" v-html="m.icon"></span>
          <span v-if="!collapsed">{{m.label}}</span>
        </router-link>
      </template>
      <div v-if="appStore.sidebarMenus.length===0 && !appStore.menuLoading" class="py-10 text-center text-slate-500 text-xs">暂无菜单</div>
    </nav>
    <!-- Bottom version -->
    <div v-if="!collapsed" class="px-4 py-3 border-t border-white/10 text-xs text-slate-500 text-center">
      v1.0.0 © 2026 HMay
    </div>
    <!-- Debug -->
    <div class="px-4 py-1 text-[10px] text-slate-600 text-center">menus: {{appStore.sidebarMenus.length}}</div>
  </aside>
</template>

<script setup lang="ts">
import {ref,onMounted,watch} from 'vue'
import {useRoute} from 'vue-router'
import {useAppStore} from '../stores/app'
const props=defineProps<{collapsed:boolean}>()
const route=useRoute()
const appStore=useAppStore()
const expandedGroups=ref<Set<string>>(new Set(['系统管理']))
function toggleGroup(label:string){
  if(expandedGroups.value.has(label))expandedGroups.value.delete(label)
  else expandedGroups.value.add(label)
}
function isActive(p:string){return route.path===p}
// Auto-expand the group containing the active route
watch(()=>route.path,(p)=>{
  for(const m of appStore.sidebarMenus){
    if(m.children && m.children.some(c=>c.path===p)){
      expandedGroups.value.add(m.label)
    }
  }
},{immediate:true})
onMounted(()=>{appStore.loadMenus()})
</script>

<style scoped>
/* :deep() targets SVGs rendered via v-html (which don't get scoped data attributes) */
nav:deep(svg) { width: 16px; height: 16px; display: block; }
.fade-enter-active, .fade-leave-active { transition: opacity 0.15s; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
.submenu-enter-active, .submenu-leave-active { transition: all 0.2s ease; overflow: hidden; }
.submenu-enter-from, .submenu-leave-to { opacity: 0; max-height: 0; }
.submenu-enter-to, .submenu-leave-from { opacity: 1; max-height: 300px; }
</style>
