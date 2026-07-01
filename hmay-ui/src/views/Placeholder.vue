<template>
  <div class="bg-white rounded-lg shadow-sm p-12 flex flex-col items-center justify-center text-center min-h-[400px]">
    <div class="w-20 h-20 rounded-full bg-gradient-to-br from-gray-100 to-gray-200 flex items-center justify-center text-4xl mb-4">🚧</div>
    <h2 class="text-xl font-semibold text-[#233948] mb-2">{{ title }}</h2>
    <p class="text-sm text-gray-500 max-w-md leading-relaxed">该模块正在开发中，敬请期待。您可以先访问其他已完成的功能模块，如账号管理、角色管理等。</p>
    <router-link to="/workbench" class="mt-6 bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-6 py-2 rounded-md shadow-sm transition active:scale-95">
      返回工作台
    </router-link>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
const route = useRoute()
const title = computed(() => (route.meta?.title as string) || '页面')
</script>
