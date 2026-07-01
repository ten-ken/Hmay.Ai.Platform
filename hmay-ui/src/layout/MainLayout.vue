<template>
  <div class="h-screen flex overflow-hidden bg-gray-100">
    <Sidebar :collapsed="collapsed"/>
    <div class="flex-1 flex flex-col overflow-hidden">
      <Header @toggle="toggleCollapsed"/>
      <!-- Tab bar -->
      <div class="h-10 bg-white border-b border-gray-200 flex items-center px-2 gap-1 flex-shrink-0 overflow-x-auto">
        <div v-for="tab in tabs" :key="tab.path"
          @click="router.push(tab.path)"
          :class="route.path===tab.path?'bg-[#233948] text-white shadow-sm':'bg-gray-100 text-gray-600 hover:bg-gray-200'"
          class="flex items-center gap-1.5 px-3 h-7 rounded text-xs cursor-pointer transition whitespace-nowrap select-none">
          <span class="w-1.5 h-1.5 rounded-full" :class="route.path===tab.path?'bg-white/80':'bg-gray-400'"></span>
          <span>{{tab.title}}</span>
          <span v-if="tab.closable" @click.stop="closeTab(tab.path)"
            class="hover:bg-black/20 rounded-full w-4 h-4 flex items-center justify-center text-xs leading-none ml-0.5">×</span>
        </div>
      </div>
      <main class="flex-1 overflow-y-auto bg-gray-100">
        <div class="p-4"><router-view :key="route.fullPath"/></div>
      </main>
    </div>
  </div>
</template>

<script setup lang="ts">
import {ref,watch} from 'vue'
import {useRoute,useRouter} from 'vue-router'
import Sidebar from './Sidebar.vue'
import Header from './Header.vue'
const collapsed=ref(false)
function toggleCollapsed(){collapsed.value=!collapsed.value}
const route=useRoute();const router=useRouter()
const tabs=ref<{path:string;title:string;closable:boolean}[]>([
  {path:'/workbench',title:'工作台',closable:false}
])
const titleMap:{[k:string]:string}={
  '/workbench':'工作台',
  '/biz/order':'订单管理',
  '/system/user':'账号管理',
  '/system/role':'角色管理',
  '/system/dept':'机构管理',
  '/system/menu':'菜单管理',
  '/system/dict':'字典管理',
  '/system/position':'职位管理',
  '/profile':'个人中心',
  '/notice':'通知公告',
  '/dev':'二次开发',
  '/log':'日志管理',
  '/help':'帮助文档'
}
watch(()=>route.path,(p)=>{
  if(p==='/login')return
  const title=titleMap[p]||'页面'
  if(!tabs.value.find(t=>t.path===p)){
    tabs.value.push({path:p,title,closable:p!=='/workbench'})
  }
},{immediate:true})
function closeTab(path:string){
  const idx=tabs.value.findIndex(t=>t.path===path)
  if(idx===-1)return
  tabs.value.splice(idx,1)
  if(route.path===path){
    const next=tabs.value[idx-1]||tabs.value[0]
    if(next)router.push(next.path)
  }
}
</script>
