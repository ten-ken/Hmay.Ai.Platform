import { defineStore } from 'pinia'
import { ref } from 'vue'
import { getMenuTree } from '../api/menu'
import { getMenuIcon } from '../utils'

export const useAppStore = defineStore('app',()=>{
  const collapsed=ref(false)
  const sidebarMenus=ref<any[]>([])
  const menuLoading=ref(false)

  function toggleCollapsed(){collapsed.value=!collapsed.value}

  // Transform backend menu tree → sidebar menu format
  function transformMenus(nodes:any[]):any[]{
    const sorted=[...nodes].sort((a,b)=>(a.orderNum||0)-(b.orderNum||0))
    const result:any[]=[]
    for(const m of sorted){
      if(m.status===0)continue // skip disabled
      const mt=Number(m.menuType)
      if(mt===1){ // directory → group
        const children=transformMenus(m.children||[])
        if(children.length>0){
          result.push({label:m.menuName,icon:getMenuIcon(m.icon),children})
        }
      }else if(mt===2){ // menu → leaf
        result.push({path:m.path,label:m.menuName,icon:getMenuIcon(m.icon)})
      }else{
        console.log('[menu] skipped item (type='+mt+', name='+m.menuName+')')
      }
    }
    return result
  }

  async function loadMenus(){
    if(sidebarMenus.value.length>0)return // already loaded
    menuLoading.value=true
    try{
      const r:any=await getMenuTree()
      console.log('[menu] API response:', r)
      if(r.code===200){
        const transformed=transformMenus(r.data||[])
        console.log('[menu] transformed:', transformed)
        sidebarMenus.value=transformed
      }else{
        console.warn('[menu] API error:', r.code, r.msg)
      }
    }catch(e){
      console.warn('[menu] load failed:', e)
      sidebarMenus.value=[]
    }finally{
      menuLoading.value=false
    }
  }

  return {collapsed,sidebarMenus,menuLoading,toggleCollapsed,loadMenus}
})
