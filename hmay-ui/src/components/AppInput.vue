<template>
  <input :value="modelValue" @input="emit('update:modelValue',($event.target as HTMLInputElement).value)"
    class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948] focus:border-[#233948] transition"
    :placeholder="placeholder" :type="type"/>
</template>

<script setup lang="ts">
withDefaults(defineProps<{modelValue?:string;placeholder?:string;type?:string}>(),{type:'text'})
const emit=defineEmits(['update:modelValue'])
</script>
