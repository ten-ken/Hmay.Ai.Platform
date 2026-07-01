<template>
  <Teleport to="body">
    <transition name="fade">
      <div v-if="visible" class="fixed inset-0 z-50 flex items-center justify-center" @click.self="close">
        <div class="absolute inset-0 bg-black/40 backdrop-blur-[1px]"></div>
        <div :class="['relative bg-white rounded-lg shadow-2xl w-full mx-4 max-h-[85vh] flex flex-col', widthClass]">
          <div class="flex items-center justify-between px-5 py-3.5 border-b border-gray-100">
            <h3 class="text-base font-semibold text-[#233948]">{{title}}</h3>
            <button @click="close" class="text-gray-400 hover:text-gray-600 hover:bg-gray-100 text-xl leading-none w-7 h-7 flex items-center justify-center rounded transition">&times;</button>
          </div>
          <div class="p-5 overflow-y-auto flex-1"><slot/></div>
          <div v-if="$slots.footer" class="flex justify-end gap-2 px-5 py-3 bg-gray-50 border-t border-gray-100 rounded-b-lg"><slot name="footer"/></div>
        </div>
      </div>
    </transition>
  </Teleport>
</template>

<script setup lang="ts">
withDefaults(defineProps<{visible:boolean;title:string;widthClass?:string}>(),{widthClass:'max-w-lg'})
const emit=defineEmits(['update:visible'])
function close(){emit('update:visible',false)}
</script>

<style scoped>
.fade-enter-active, .fade-leave-active { transition: opacity 0.2s ease; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
</style>
