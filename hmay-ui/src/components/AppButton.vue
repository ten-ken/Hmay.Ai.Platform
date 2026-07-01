<template>
  <button :disabled="disabled"
    :class="[btnClass,sizeClass,{ 'opacity-50 cursor-not-allowed':disabled }]"
    @click="$emit('click')"
    class="inline-flex items-center justify-center font-medium rounded-md transition-all duration-150 active:scale-95 shadow-sm hover:shadow">
    <slot/>
  </button>
</template>

<script setup lang="ts">
import {computed} from 'vue'
const props=withDefaults(defineProps<{color?:'blue'|'green'|'red'|'gray'|'orange'|'black';size?:'sm'|'md'|'lg';disabled?:boolean}>(),{color:'blue',size:'md'})
defineEmits(['click'])
const colors:Record<string,string>={
  blue:'bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white',
  green:'bg-gradient-to-b from-green-500 to-green-600 hover:from-green-600 hover:to-green-700 text-white',
  red:'bg-gradient-to-b from-red-500 to-red-600 hover:from-red-600 hover:to-red-700 text-white',
  gray:'bg-gradient-to-b from-gray-100 to-gray-200 hover:from-gray-200 hover:to-gray-300 text-gray-700 border border-gray-300',
  orange:'bg-gradient-to-b from-orange-500 to-orange-600 hover:from-orange-600 hover:to-orange-700 text-white',
  black:'bg-gradient-to-b from-gray-700 to-gray-800 hover:from-gray-800 hover:to-gray-900 text-white'
}
const sizes:Record<string,string>={sm:'px-2.5 py-1 text-xs gap-1',md:'px-4 py-1.5 text-sm gap-1.5',lg:'px-6 py-2.5 text-base gap-2'}
const btnClass=computed(()=>colors[props.color]||colors.blue)
const sizeClass=computed(()=>sizes[props.size]||sizes.md)
</script>
