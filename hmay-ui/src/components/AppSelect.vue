<template>
  <select :value="modelValue" @change="emit('update:modelValue',($event.target as HTMLSelectElement).value)"
    class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948] focus:border-[#233948] transition bg-white">
    <option v-for="o in options" :key="o.value" :value="o.value">{{o.label}}</option>
  </select>
</template>

<script setup lang="ts">
defineProps<{modelValue?:any;options:{label:string;value:any}[]}>()
const emit=defineEmits(['update:modelValue'])
</script>
