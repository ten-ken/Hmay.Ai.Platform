<template>
  <div class="min-h-screen flex">
    <!-- Left: Illustration Area -->
    <div class="hidden lg:flex lg:w-[55%] relative overflow-hidden bg-gradient-to-br from-slate-100 via-purple-50 to-pink-50">
      <!-- Decorative background circles -->
      <div class="absolute -top-32 -right-32 w-[28rem] h-[28rem] rounded-full bg-gradient-to-br from-purple-200/50 to-pink-200/40 blur-2xl"></div>
      <div class="absolute -bottom-40 -left-32 w-[26rem] h-[26rem] rounded-full bg-gradient-to-tr from-slate-300/40 to-purple-200/40 blur-2xl"></div>
      <div class="absolute top-1/3 left-1/4 w-40 h-40 rounded-full bg-pink-200/30 blur-3xl"></div>

      <!-- Floating decorative shapes -->
      <div class="absolute top-20 left-20 w-12 h-12 rounded-lg bg-purple-300/40 rotate-12 backdrop-blur-sm"></div>
      <div class="absolute top-32 right-32 w-8 h-8 rounded-full bg-pink-300/50"></div>
      <div class="absolute bottom-44 left-16 w-10 h-10 rounded bg-slate-400/30 -rotate-6"></div>
      <div class="absolute top-1/2 right-16 w-6 h-6 rounded-full bg-purple-400/40"></div>

      <!-- Main illustration content -->
      <div class="relative z-10 w-full h-full flex flex-col items-center justify-center px-12">
        <!-- Top: Bar chart decoration -->
        <div class="absolute top-24 left-1/2 -translate-x-1/2 flex items-end gap-2.5 opacity-80">
          <div class="w-7 h-14 rounded-t-md bg-gradient-to-t from-purple-500/70 to-purple-300/70"></div>
          <div class="w-7 h-24 rounded-t-md bg-gradient-to-t from-pink-500/70 to-pink-300/70"></div>
          <div class="w-7 h-18 rounded-t-md bg-gradient-to-t from-purple-500/70 to-purple-300/70" style="height:4.5rem"></div>
          <div class="w-7 h-20 rounded-t-md bg-gradient-to-t from-slate-500/70 to-slate-300/70"></div>
          <div class="w-7 h-12 rounded-t-md bg-gradient-to-t from-pink-500/70 to-pink-300/70"></div>
        </div>

        <!-- Center: People sitting with laptops (flat illustration) -->
        <div class="relative mt-20">
          <svg width="420" height="280" viewBox="0 0 420 280" fill="none" xmlns="http://www.w3.org/2000/svg">
            <!-- Ground shadow -->
            <ellipse cx="210" cy="265" rx="180" ry="12" fill="#233948" opacity="0.08"/>

            <!-- Person 1 (left, purple) -->
            <g>
              <!-- Body -->
              <path d="M70 200 Q70 160 100 160 L140 160 Q170 160 170 200 L170 250 L70 250 Z" fill="#6d5bb8"/>
              <!-- Head -->
              <circle cx="120" cy="130" r="26" fill="#f4c9a8"/>
              <!-- Hair -->
              <path d="M96 125 Q96 105 120 105 Q144 105 144 125 L144 118 Q144 110 120 110 Q96 110 96 118 Z" fill="#3d2e5c"/>
              <!-- Laptop -->
              <rect x="95" y="195" width="50" height="32" rx="3" fill="#2a3845"/>
              <rect x="99" y="199" width="42" height="24" rx="1" fill="#5b7a99"/>
              <rect x="88" y="227" width="64" height="5" rx="2" fill="#1f2d38"/>
              <!-- Arms -->
              <path d="M95 195 L85 215 L95 220" stroke="#f4c9a8" stroke-width="8" stroke-linecap="round" fill="none"/>
              <path d="M145 195 L155 215 L145 220" stroke="#f4c9a8" stroke-width="8" stroke-linecap="round" fill="none"/>
            </g>

            <!-- Person 2 (center, pink) -->
            <g>
              <!-- Body -->
              <path d="M175 195 Q175 155 205 155 L245 155 Q275 155 275 195 L275 250 L175 250 Z" fill="#d65b8f"/>
              <!-- Head -->
              <circle cx="225" cy="125" r="28" fill="#f4c9a8"/>
              <!-- Hair (longer) -->
              <path d="M97 0 L97 0" transform="translate(128 105)" fill="none"/>
              <path d="M197 120 Q197 100 225 100 Q253 100 253 120 L253 145 Q253 150 248 150 L247 135 Q247 115 225 115 Q203 115 203 135 L202 150 Q197 150 197 145 Z" fill="#5c2d44"/>
              <path d="M200 130 Q198 160 195 175 L205 175 Q207 160 208 135 Z" fill="#5c2d44"/>
              <path d="M250 130 Q252 160 255 175 L245 175 Q243 160 242 135 Z" fill="#5c2d44"/>
              <!-- Laptop -->
              <rect x="200" y="190" width="50" height="32" rx="3" fill="#2a3845"/>
              <rect x="204" y="194" width="42" height="24" rx="1" fill="#5b7a99"/>
              <rect x="193" y="222" width="64" height="5" rx="2" fill="#1f2d38"/>
              <!-- Arms -->
              <path d="M200 190 L190 210 L200 215" stroke="#f4c9a8" stroke-width="8" stroke-linecap="round" fill="none"/>
              <path d="M250 190 L260 210 L250 215" stroke="#f4c9a8" stroke-width="8" stroke-linecap="round" fill="none"/>
            </g>

            <!-- Person 3 (right, slate) -->
            <g>
              <!-- Body -->
              <path d="M280 200 Q280 162 310 162 L350 162 Q380 162 380 200 L380 250 L280 250 Z" fill="#4a6378"/>
              <!-- Head -->
              <circle cx="330" cy="132" r="26" fill="#f4c9a8"/>
              <!-- Hair -->
              <path d="M306 127 Q306 107 330 107 Q354 107 354 127 L354 120 Q354 112 330 112 Q306 112 306 120 Z" fill="#2a3845"/>
              <!-- Laptop -->
              <rect x="305" y="195" width="50" height="32" rx="3" fill="#2a3845"/>
              <rect x="309" y="199" width="42" height="24" rx="1" fill="#5b7a99"/>
              <rect x="298" y="227" width="64" height="5" rx="2" fill="#1f2d38"/>
              <!-- Arms -->
              <path d="M305 195 L295 215 L305 220" stroke="#f4c9a8" stroke-width="8" stroke-linecap="round" fill="none"/>
              <path d="M355 195 L365 215 L355 220" stroke="#f4c9a8" stroke-width="8" stroke-linecap="round" fill="none"/>
            </g>

            <!-- CC Logo badge -->
            <g transform="translate(330 40)">
              <rect x="0" y="0" width="56" height="56" rx="14" fill="#233948"/>
              <text x="28" y="36" font-family="Arial, sans-serif" font-size="22" font-weight="bold" fill="white" text-anchor="middle">CC</text>
            </g>

            <!-- Floating dots -->
            <circle cx="60" cy="80" r="4" fill="#d65b8f" opacity="0.6"/>
            <circle cx="380" cy="100" r="5" fill="#6d5bb8" opacity="0.6"/>
            <circle cx="40" cy="180" r="3" fill="#4a6378" opacity="0.6"/>
          </svg>
        </div>

        <!-- Bottom slogan -->
        <div class="absolute bottom-16 left-1/2 -translate-x-1/2 text-center">
          <h2 class="text-2xl font-bold text-[#233948] mb-2 tracking-wide">HMay 后台管理系统</h2>
          <p class="text-sm text-slate-500">高效 · 安全 · 智能的企业级管理平台</p>
        </div>
      </div>
    </div>

    <!-- Right: Login Form Card -->
    <div class="w-full lg:w-[45%] flex items-center justify-center bg-gradient-to-br from-slate-50 to-gray-100 px-4">
      <div class="w-full max-w-sm">
        <!-- Card -->
        <div class="bg-white rounded-xl shadow-xl border border-gray-100 p-8 relative">
          <!-- QR code icon (top right) -->
          <div class="absolute top-4 right-4 w-9 h-9 rounded-md border border-gray-200 flex items-center justify-center text-gray-400 hover:text-[#233948] hover:border-[#233948] cursor-pointer transition" title="扫码登录">
            <svg class="w-5 h-5" fill="currentColor" viewBox="0 0 24 24">
              <path d="M3 3h7v7H3V3zm2 2v3h3V5H5zm9-2h7v7h-7V3zm2 2v3h3V5h-3zM3 14h7v7H3v-7zm2 2v3h3v-3H5zm9-2h3v3h-3v-3zm5 0h2v2h-2v-2zm-5 5h3v2h-3v-2zm5 0h2v2h-2v-2zm0-3h2v2h-2v-2z"/>
            </svg>
          </div>

          <!-- Title -->
          <h1 class="text-2xl font-bold text-[#233948] mb-1">HMay</h1>
          <p class="text-xs text-gray-400 mb-6">欢迎登录，请输入您的账号信息</p>

          <!-- Tabs -->
          <div class="flex gap-6 border-b border-gray-200 mb-6">
            <button @click="loginType='username'"
              :class="loginType==='username'?'text-[#233948] border-[#233948]':'text-gray-400 border-transparent hover:text-gray-600'"
              class="pb-2.5 text-sm font-medium border-b-2 transition">用户名登录</button>
<!--            <button @click="loginType='sms'"
              :class="loginType==='sms'?'text-[#233948] border-[#233948]':'text-gray-400 border-transparent hover:text-gray-600'"
              class="pb-2.5 text-sm font-medium border-b-2 transition">短信登录</button>-->
          </div>

          <!-- Form -->
          <div class="space-y-4">
            <!-- Username -->
            <div>
              <label class="block text-xs text-gray-500 mb-1.5">用户名</label>
              <div class="relative">
                <span class="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400">
                  <svg class="w-4 h-4" fill="currentColor" viewBox="0 0 24 24">
                    <path d="M12 12c2.21 0 4-1.79 4-4s-1.79-4-4-4-4 1.79-4 4 1.79 4 4 4zm0 2c-2.67 0-8 1.34-8 4v2h16v-2c0-2.66-5.33-4-8-4z"/>
                  </svg>
                </span>
                <input v-model="username" type="text"
                  class="w-full border border-gray-300 rounded-md pl-9 pr-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"
                  placeholder="请输入用户名"/>
              </div>
            </div>

            <!-- Password -->
            <div>
              <label class="block text-xs text-gray-500 mb-1.5">密码</label>
              <div class="relative">
                <span class="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400">
                  <svg class="w-4 h-4" fill="currentColor" viewBox="0 0 24 24">
                    <path d="M18 8h-1V6c0-2.76-2.24-5-5-5S7 3.24 7 6v2H6c-1.1 0-2 .9-2 2v10c0 1.1.9 2 2 2h12c1.1 0 2-.9 2-2V10c0-1.1-.9-2-2-2zm-6 9c-1.1 0-2-.9-2-2s.9-2 2-2 2 .9 2 2-.9 2-2 2zm3.1-9H8.9V6c0-1.71 1.39-3.1 3.1-3.1 1.71 0 3.1 1.39 3.1 3.1v2z"/>
                  </svg>
                </span>
                <input v-model="password" :type="showPassword?'text':'password'"
                  class="w-full border border-gray-300 rounded-md pl-9 pr-9 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"
                  placeholder="请输入密码"/>
                <button @click="showPassword=!showPassword" type="button"
                  class="absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-[#233948] transition">
                  <svg v-if="!showPassword" class="w-4 h-4" fill="currentColor" viewBox="0 0 24 24">
                    <path d="M12 4.5C7 4.5 2.73 7.61 1 12c1.73 4.39 6 7.5 11 7.5s9.27-3.11 11-7.5c-1.73-4.39-6-7.5-11-7.5zM12 17c-2.76 0-5-2.24-5-5s2.24-5 5-5 5 2.24 5 5-2.24 5-5 5zm0-8c-1.66 0-3 1.34-3 3s1.34 3 3 3 3-1.34 3-3-1.34-3-3-3z"/>
                  </svg>
                  <svg v-else class="w-4 h-4" fill="currentColor" viewBox="0 0 24 24">
                    <path d="M12 7c2.76 0 5 2.24 5 5 0 .65-.13 1.26-.36 1.83l2.92 2.92c1.51-1.26 2.7-2.89 3.43-4.75-1.73-4.39-6-7.5-11-7.5-1.4 0-2.74.25-3.98.7l2.16 2.16C10.74 7.13 11.35 7 12 7zM2 4.27l2.28 2.28.46.46C3.08 8.3 1.78 10.02 1 12c1.73 4.39 6 7.5 11 7.5 1.55 0 3.03-.3 4.38-.84l.42.42L19.73 22 21 20.73 3.27 3 2 4.27zM7.53 9.8l1.55 1.55c-.05.21-.08.43-.08.65 0 1.66 1.34 3 3 3 .22 0 .44-.03.65-.08l1.55 1.55c-.67.33-1.41.53-2.2.53-2.76 0-5-2.24-5-5 0-.79.2-1.53.53-2.2zm4.31-.78l3.15 3.15.02-.16c0-1.66-1.34-3-3-3l-.17.01z"/>
                  </svg>
                </button>
              </div>
            </div>

            <!-- Remember & forgot -->
            <div class="flex items-center justify-between text-xs">
              <label class="flex items-center gap-1.5 text-gray-500 cursor-pointer">
                <input v-model="remember" type="checkbox" class="rounded border-gray-300 text-[#233948] focus:ring-[#233948]/20"/>
                <span>记住我</span>
              </label>
              <a class="text-[#233948] hover:underline cursor-pointer">忘记密码？</a>
            </div>

            <!-- Error message -->
            <p v-if="error" class="text-red-500 text-xs text-center bg-red-50 py-2 rounded">{{error}}</p>

            <!-- Login Button -->
            <button @click="handleLogin" :disabled="loading"
              class="w-full bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white font-medium py-2.5 rounded-md transition-all duration-150 active:scale-[0.98] shadow-md disabled:opacity-60 tracking-wider">
              {{loading?'登录中...':'登 录'}}
            </button>
          </div>

          <!-- Footer hint -->
          <p class="text-xs text-gray-400 mt-6 text-center leading-relaxed">
            建议使用 Chrome、Microsoft Edge 79+ 版本浏览器
          </p>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import {ref} from 'vue'
import {useAuthStore} from '../stores/auth'
import {useRouter} from 'vue-router'
const auth=useAuthStore();const router=useRouter()
// Display logout reason (e.g. token expired) and clear it
const reason=auth.logoutReason
if(reason)auth.clearLogoutReason()
const username=ref('admin');const password=ref('admin123');const error=ref('')
if(reason)error.value=reason
const loginType=ref('username');const showPassword=ref(false);const remember=ref(true);const loading=ref(false)
async function handleLogin(){
  error.value='';loading.value=true
  try{
    const r:any=await auth.login(username.value,password.value)
    if(r.code===200){error.value='';router.push('/workbench')}
    else error.value=r.msg||'登录失败'
  }catch(e:any){error.value=e?.response?.data?.msg||'网络错误，请检查后端服务是否启动'}
  finally{loading.value=false}
}
</script>
