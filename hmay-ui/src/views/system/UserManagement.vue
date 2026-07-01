<template>
  <div class="flex gap-4 h-full">
    <!-- Left: Department Tree -->
    <div class="w-56 bg-white rounded-lg shadow-sm p-3 flex-shrink-0 flex flex-col">
      <div class="flex items-center justify-between mb-2 px-1">
        <span class="text-sm font-semibold text-[#233948]">机构名称</span>
        <button class="text-gray-400 hover:text-[#233948] text-xs w-5 h-5 flex items-center justify-center rounded hover:bg-gray-100" @click="loadDeptTree" title="刷新">↻</button>
      </div>
      <div class="text-xs text-gray-400 mb-2 px-1" v-if="selDeptName">当前：{{selDeptName}}</div>
      <div class="flex-1 overflow-y-auto -mx-1 px-1">
        <AppTree :data="deptTree" :selectedId="selDeptId" @select="onDeptSelect"/>
      </div>
    </div>

    <!-- Right: Main Content -->
    <div class="flex-1 bg-white rounded-lg shadow-sm p-4 flex flex-col min-w-0">
      <!-- Search / Filter -->
      <div class="flex items-center gap-3 mb-4 flex-wrap">
        <div class="flex items-center gap-2">
          <label class="text-sm text-gray-600 whitespace-nowrap">账号</label>
          <input v-model="filters.username" @keyup.enter="search"
            class="border border-gray-300 rounded-md px-3 py-1.5 text-sm w-44 focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"
            placeholder="请输入账号"/>
        </div>
        <div class="flex items-center gap-2">
          <label class="text-sm text-gray-600 whitespace-nowrap">手机号码</label>
          <input v-model="filters.phone" @keyup.enter="search"
            class="border border-gray-300 rounded-md px-3 py-1.5 text-sm w-44 focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"
            placeholder="请输入手机号码"/>
        </div>
        <button @click="search" class="bg-gradient-to-b from-orange-500 to-orange-600 hover:from-orange-600 hover:to-orange-700 text-white text-sm px-4 py-1.5 rounded-md shadow-sm flex items-center gap-1 transition active:scale-95">
          <svg class="w-3.5 h-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"/></svg>
          查询
        </button>
        <button @click="reset" class="border border-gray-300 hover:bg-gray-50 text-gray-600 text-sm px-4 py-1.5 rounded-md transition">重置</button>
        <button @click="openAdd" v-permission="'system:user:create'" class="ml-auto bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm flex items-center gap-1 transition active:scale-95">
          <span class="text-base leading-none">+</span> 新增
        </button>
      </div>

      <!-- Data Table -->
      <div class="flex-1 overflow-auto border border-gray-200 rounded-md">
        <table class="w-full text-sm">
          <thead>
            <tr class="bg-gray-50 text-gray-600 border-b">
              <th class="py-2.5 px-3 text-left font-medium w-12">序号</th>
              <th class="py-2.5 px-3 text-left font-medium">账号</th>
              <th class="py-2.5 px-3 text-left font-medium">昵称</th>
              <th class="py-2.5 px-3 text-center font-medium w-16">头像</th>
              <th class="py-2.5 px-3 text-left font-medium">姓名</th>
              <th class="py-2.5 px-3 text-left font-medium">出生日期</th>
              <th class="py-2.5 px-3 text-center font-medium w-16">性别</th>
             <th class="py-2.5 px-3 text-left font-medium">手机号码</th>
              <th class="py-2.5 px-3 text-left font-medium">角色</th>
             <th class="py-2.5 px-3 text-center font-medium w-20">状态</th>
              <th class="py-2.5 px-3 text-center font-medium w-28">操作</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(r,idx) in list" :key="r.id" class="border-b border-gray-100 hover:bg-gray-50 transition">
              <td class="py-2.5 px-3 text-gray-500">{{(page-1)*size+idx+1}}</td>
              <td class="py-2.5 px-3 text-gray-800 font-medium">{{r.username}}</td>
              <td class="py-2.5 px-3 text-gray-600">{{r.nickname}}</td>
              <td class="py-2.5 px-3 text-center">
                <div class="w-8 h-8 rounded-full bg-gradient-to-br from-[#4d6b80] to-[#233948] text-white text-xs flex items-center justify-center mx-auto font-medium">{{(r.nickname||r.username||'?').charAt(0).toUpperCase()}}</div>
              </td>
              <td class="py-2.5 px-3 text-gray-600">{{r.realName||'-'}}</td>
              <td class="py-2.5 px-3 text-gray-600">{{r.birthday||'-'}}</td>
              <td class="py-2.5 px-3 text-center">
                <span :class="getGenderInfo(r.gender).color" class="inline-block px-2 py-0.5 rounded text-xs">{{getGenderInfo(r.gender).label}}</span>
              </td>
             <td class="py-2.5 px-3 text-gray-600">{{r.phone||'-'}}</td>
              <td class="py-2.5 px-3 text-gray-600">{{(r.roles||[]).join(', ')||'-'}}</td>
             <td class="py-2.5 px-3 text-center">
                <button @click="toggleStatus(r)"
                  :class="r.status===1?'bg-[#233948]':'bg-gray-300'"
                  class="relative w-9 h-5 rounded-full transition-colors">
                  <span :class="r.status===1?'translate-x-4':'translate-x-0.5'" class="absolute top-0.5 left-0 w-4 h-4 bg-white rounded-full shadow transition-transform"></span>
                </button>
              </td>
              <td class="py-2.5 px-3 text-center">
                <button @click="openEdit(r)" v-permission="'system:user:update'" class="text-[#233948] hover:underline text-xs mr-2">编辑</button>
                <button @click="handleDel(r)" v-permission="'system:user:delete'" class="text-red-500 hover:underline text-xs">删除</button>
              </td>
            </tr>
            <tr v-if="!list.length">
              <td colspan="10" class="py-12 text-center text-gray-400">
                <div class="flex flex-col items-center gap-2">
                  <span class="text-3xl">📭</span>
                  <span>暂无数据</span>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <AppPagination :page="page" :size="size" :total="total" @update:page="p=>{page=p;load()}"/>
    </div>

    <!-- Add/Edit Modal -->
    <AppModal :visible="showModal" @update:visible="showModal=$event" :title="editId?'编辑账号':'新增账号'" class="z-50">
      <div class="space-y-4">
        <div class="grid grid-cols-2 gap-x-5 gap-y-4">
          <div>
            <label class="block text-sm text-gray-700 mb-1.5">账号 <span class="text-red-500">*</span></label>
            <input v-model="form.username" :disabled="editId>0"
              class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] disabled:bg-gray-100 disabled:text-gray-500 transition"/>
          </div>
          <div>
            <label class="block text-sm text-gray-700 mb-1.5">昵称 <span class="text-red-500">*</span></label>
            <input v-model="form.nickname"
              class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
          </div>
          <div v-if="!editId">
            <label class="block text-sm text-gray-700 mb-1.5">密码 <span v-if="!editId" class="text-red-500">*</span></label>
            <input v-model="form.password" type="password"
              :placeholder="editId?'留空则不修改':'请输入密码'"
              class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
          </div>
          <div>
            <label class="block text-sm text-gray-700 mb-1.5">姓名</label>
            <input v-model="form.realName"
              class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
          </div>
          <div>
            <label class="block text-sm text-gray-700 mb-1.5">出生日期</label>
            <input v-model="form.birthday" type="date"
              class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
          </div>
          <div>
            <label class="block text-sm text-gray-700 mb-1.5">性别</label>
            <select v-model="form.gender"
              class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] bg-white transition">
              <option :value="1">男</option>
              <option :value="2">女</option>
              <option :value="0">未知</option>
            </select>
          </div>
          <div>
            <label class="block text-sm text-gray-700 mb-1.5">手机号码</label>
            <input v-model="form.phone"
              class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
          </div>
          <div>
            <label class="block text-sm text-gray-700 mb-1.5">所属机构</label>
            <select v-model="form.deptId"
              class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] bg-white transition">
              <option :value="0">请选择</option>
              <option v-for="d in flatDepts" :key="d.id" :value="d.id">{{'　'.repeat(d._level)}}{{d.deptName}}</option>
            </select>
          </div>
        </div>
        <div class="pt-2 border-t border-gray-100">
          <label class="block text-sm text-gray-700 mb-2">状态</label>
          <label class="inline-flex items-center gap-2 cursor-pointer">
            <input type="checkbox" v-model="form.status" :true-value="1" :false-value="0" class="rounded"/>
            <span class="text-sm text-gray-700">启用</span>
          </label>
        </div>
      </div>
      <template #footer>
        <button @click="showModal=false" class="border border-gray-300 hover:bg-gray-50 text-gray-600 text-sm px-4 py-1.5 rounded-md transition">取消</button>
        <button @click="handleSave" class="bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm transition">确定</button>
      </template>
    </AppModal>

    <!-- Delete Confirm Dialog -->
    <ConfirmDialog :visible="delVisible" title="删除确认" :message="delMessage" type="warning"
      confirmText="确认删除" @update:visible="delVisible=$event" @confirm="doDelete"/>
    <!-- Alert Dialog -->
    <ConfirmDialog :visible="alertVisible" title="提示" :message="alertMessage" type="info"
      confirmText="知道了" :showCancel="false" @update:visible="alertVisible=$event"/>
  </div>
</template>

<script setup lang="ts">
import {ref,reactive,onMounted,computed} from 'vue'
import {getUserPage,createUser,updateUser,deleteUser,toggleUserStatus} from '../../api/user'
import {getDeptTree} from '../../api/dept'
import {getGenderInfo} from '../../utils'
import AppModal from '../../components/AppModal.vue'
import AppPagination from '../../components/AppPagination.vue'
import AppTree from '../../components/AppTree.vue'
import ConfirmDialog from '../../components/ConfirmDialog.vue'
const delVisible=ref(false);const delMessage=ref('');const pendingDel=ref<any>(null)
const alertVisible=ref(false);const alertMessage=ref('')
function showAlert(msg:string){alertMessage.value=msg;alertVisible.value=true}
const list=ref<any[]>([]);const page=ref(1);const size=ref(10);const total=ref(0)
const filters=reactive({username:'',phone:''})
const deptTree=ref<any[]>([])
const selDeptId=ref(0);const selDeptName=ref('')
const showModal=ref(false);const editId=ref(0)
const form=ref<any>({username:'',password:'',nickname:'',realName:'',birthday:'',gender:1,phone:'',deptId:0,status:1})
function flatten(nodes:any[],level=0):any[]{
  const result:any[]=[]
  for(const n of nodes){
    result.push({...n,_level:level})
    if(n.children&&n.children.length)result.push(...flatten(n.children,level+1))
  }
  return result
}
const flatDepts=computed(()=>flatten(deptTree.value))
async function loadDeptTree(){const r:any=await getDeptTree();if(r.code===200)deptTree.value=r.data}
function onDeptSelect(n:any){selDeptId.value=n.id;selDeptName.value=n.deptName;page.value=1;load()}
async function load(){
  const r:any=await getUserPage(page.value,size.value,filters.username,selDeptId.value||undefined)
  if(r.code===200){list.value=r.data.items||[];total.value=r.data.total}
}
function search(){page.value=1;load()}
function reset(){filters.username='';filters.phone='';selDeptId.value=0;selDeptName.value='';page.value=1;load()}
function openAdd(){
  editId.value=0
  form.value={username:'',password:'123456',nickname:'',realName:'',birthday:'',gender:1,phone:'',deptId:selDeptId.value||0,status:1}
  showModal.value=true
}
function openEdit(row:any){
  editId.value=row.id
  form.value={...row}
  showModal.value=true
}
async function handleSave(){
  if(!form.value.username||!form.value.nickname){showAlert('请填写账号和昵称');return}
  if(editId.value){
    delete form.value.password
    const r:any=await updateUser(editId.value,form.value)
    if(r.code===200){showModal.value=false;load()}
  }else{
    const r:any=await createUser(form.value)
    if(r.code===200){showModal.value=false;load()}
  }
}
async function handleDel(r:any){
  pendingDel.value=r
  delMessage.value='确认删除账号「'+r.username+'」吗？删除后不可恢复。'
  delVisible.value=true
}
async function doDelete(){
  if(!pendingDel.value)return
  const res:any=await deleteUser(pendingDel.value.id)
  if(res.code===200)load()
  pendingDel.value=null
}
async function toggleStatus(r:any){
  const newStatus=r.status===1?0:1
  const res:any=await toggleUserStatus(r.id,newStatus)
  if(res.code===200){r.status=newStatus}
}
onMounted(()=>{loadDeptTree();load()})
</script>
