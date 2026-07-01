<template>
  <ul class="space-y-0.5">
    <li v-for="node in data" :key="node.id">
      <div @click="$emit('select',node)" :class="{'bg-[#e1e7eb] text-[#233948] font-medium':selectedId===node.id}"
        class="flex items-center gap-1.5 px-2.5 py-1.5 rounded cursor-pointer hover:bg-gray-100 text-sm transition group">
        <span v-if="node.children?.length" @click.stop="toggle(node.id)" class="text-gray-400 w-4 h-4 flex items-center justify-center hover:text-[#233948] text-[10px] transition-transform" :class="expanded.has(node.id)?'rotate-90':''">▶</span>
        <span v-else class="w-4 h-4 flex items-center justify-center text-gray-300 text-xs">●</span>
        <span class="truncate">{{node.deptName||node.menuName||node.label}}</span>
      </div>
      <div v-if="node.children?.length&&expanded.has(node.id)" class="ml-2 border-l border-gray-200 pl-1.5 mt-0.5">
        <AppTree :data="node.children" :selectedId="selectedId" @select="n=>$emit('select',n)"/>
      </div>
    </li>
  </ul>
</template>

<script setup lang="ts">
import {ref,watch} from 'vue'
const props=defineProps<{data:any[];selectedId?:number}>()
defineEmits(['select'])
const expanded=ref<Set<number>>(new Set())
// Auto-expand top-level nodes with children
watch(()=>props.data,(d)=>{
  if(d){
    d.forEach(n=>{if(n.children?.length)expanded.value.add(n.id)})
  }
},{immediate:true})
function toggle(id:number){if(expanded.value.has(id))expanded.value.delete(id);else expanded.value.add(id)}
</script>
