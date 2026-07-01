<template>
  <Teleport to="body">
    <transition name="fade">
      <div v-if="visible" class="fixed inset-0 z-[60] flex items-center justify-center" @click.self="cancel">
        <div class="absolute inset-0 bg-black/40 backdrop-blur-[1px]"></div>
        <div class="relative bg-white rounded-lg shadow-2xl w-full max-w-sm mx-4">
          <div class="px-5 pt-5 pb-4">
            <div class="flex items-start gap-3">
              <div v-if="type==='warning'" class="w-10 h-10 rounded-full bg-red-50 flex items-center justify-center flex-shrink-0">
                <svg class="w-5 h-5 text-red-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z"/>
                </svg>
              </div>
              <div v-else class="w-10 h-10 rounded-full bg-blue-50 flex items-center justify-center flex-shrink-0">
                <svg class="w-5 h-5 text-[#233948]" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"/>
                </svg>
              </div>
              <div class="flex-1 min-w-0">
                <h3 class="text-base font-semibold text-[#233948]">{{title}}</h3>
                <p class="text-sm text-gray-500 mt-1 leading-relaxed">{{message}}</p>
              </div>
            </div>
          </div>
          <div class="flex justify-end gap-2 px-5 py-3 bg-gray-50 border-t border-gray-100 rounded-b-lg">
            <button v-if="showCancel" @click="cancel" class="border border-gray-300 hover:bg-gray-50 text-gray-600 text-sm px-4 py-1.5 rounded-md transition">{{cancelText}}</button>
            <button @click="confirm" :class="type==='warning'?'bg-gradient-to-b from-red-500 to-red-600 hover:from-red-600 hover:to-red-700':'bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453]'" class="text-white text-sm px-4 py-1.5 rounded-md shadow-sm transition active:scale-95">{{confirmText}}</button>
          </div>
        </div>
      </div>
    </transition>
  </Teleport>
</template>

<script setup lang="ts">
const props=withDefaults(defineProps<{
  visible:boolean
  title:string
  message:string
  type?:'warning'|'info'
  confirmText?:string
  cancelText?:string
  showCancel?:boolean
}>(),{
  type:'warning',
  confirmText:'确认',
  cancelText:'取消',
  showCancel:true
})
const emit=defineEmits(['confirm','cancel','update:visible'])
function cancel(){emit('update:visible',false);emit('cancel')}
function confirm(){emit('update:visible',false);emit('confirm')}
</script>

<style scoped>
.fade-enter-active, .fade-leave-active { transition: opacity 0.2s ease; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
</style>
