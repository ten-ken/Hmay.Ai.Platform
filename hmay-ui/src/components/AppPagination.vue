<template>
  <div class="flex items-center justify-between mt-4 text-sm text-gray-600">
    <span>共 {{total}} 条</span>
    <div class="flex items-center gap-1">
      <select v-model="sizeModel" class="border border-gray-300 rounded px-2 py-1 text-xs focus:outline-none focus:border-[#233948]">
        <option :value="10">10条/页</option>
        <option :value="20">20条/页</option>
        <option :value="50">50条/页</option>
      </select>
      <button @click="go(page-1)" :disabled="page<=1" class="px-2.5 py-1 rounded border border-gray-300 hover:bg-gray-50 disabled:opacity-40 disabled:cursor-not-allowed transition">上一页</button>
      <span class="px-3 py-1 bg-[#233948] text-white rounded font-medium">{{page}}</span>
      <button @click="go(page+1)" :disabled="page>=Math.ceil(total/size)" class="px-2.5 py-1 rounded border border-gray-300 hover:bg-gray-50 disabled:opacity-40 disabled:cursor-not-allowed transition">下一页</button>
    </div>
  </div>
</template>

<script setup lang="ts">
import {computed} from 'vue'
const props=defineProps<{page:number;size:number;total:number}>()
const emit=defineEmits(['update:page','update:size'])
const sizeModel=computed({get:()=>props.size,set:v=>emit('update:size',v)})
function go(p:number){if(p>=1&&p<=Math.ceil(props.total/props.size))emit('update:page',p)}
</script>
