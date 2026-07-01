<template>
  <div class="bg-white rounded-lg shadow-sm p-4">
    <div class="flex items-center gap-3 mb-4 flex-wrap">
      <input v-model="keyword" @keyup.enter="search" placeholder="角色名称 / 权限字符"
        class="border border-gray-300 rounded-md px-3 py-1.5 text-sm w-56 focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
      <button @click="search" class="bg-gradient-to-b from-orange-500 to-orange-600 hover:from-orange-600 hover:to-orange-700 text-white text-sm px-4 py-1.5 rounded-md shadow-sm transition active:scale-95">查询</button>
      <button @click="keyword='';search()" class="border border-gray-300 hover:bg-gray-50 text-gray-600 text-sm px-4 py-1.5 rounded-md transition">重置</button>
      <button @click="openAdd" v-permission="'system:role:create'" class="ml-auto bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm flex items-center gap-1 transition active:scale-95"><span class="text-base leading-none">+</span> 新增</button>
    </div>
    <div class="overflow-auto border border-gray-200 rounded">
      <table class="w-full text-sm">
        <thead><tr class="bg-gray-50 text-gray-600 border-b">
          <th class="py-2.5 px-3 text-left font-medium">序号</th>
          <th class="py-2.5 px-3 text-left font-medium">角色名称</th>
          <th class="py-2.5 px-3 text-left font-medium">权限字符</th>
          <th class="py-2.5 px-3 text-left font-medium">数据范围</th>
          <th class="py-2.5 px-3 text-center font-medium">状态</th>
          <th class="py-2.5 px-3 text-center font-medium">操作</th>
        </tr></thead>
        <tbody>
          <tr v-for="(r,idx) in list" :key="r.id" class="border-b border-gray-100 hover:bg-gray-50 transition">
            <td class="py-2.5 px-3 text-gray-500">{{(page-1)*size+idx+1}}</td>
            <td class="py-2.5 px-3 text-gray-800">{{r.roleName}}</td>
            <td class="py-2.5 px-3 text-gray-600">{{r.roleKey}}</td>
            <td class="py-2.5 px-3 text-gray-600">{{getDataScope(r.dataScope)}}</td>
            <td class="py-2.5 px-3 text-center">
              <span :class="getStatusInfo(r.status).color" class="inline-block px-2 py-0.5 rounded text-xs">{{getStatusInfo(r.status).label}}</span>
            </td>
            <td class="py-2.5 px-3 text-center whitespace-nowrap">
             <button @click="openEdit(r)" v-permission="'system:role:update'" class="text-[#233948] hover:text-[#4d6b80] text-xs mr-3">编辑</button>
              <button @click="openAssignUsers(r)" v-permission="'system:role:update'" class="text-[#233948] hover:text-[#4d6b80] text-xs mr-3">分配</button>
             <button @click="handleDel(r)" v-permission="'system:role:delete'" class="text-red-500 hover:text-red-700 text-xs">删除</button>
            </td>
          </tr>
          <tr v-if="!list.length"><td colspan="6" class="py-12 text-center text-gray-400">暂无数据</td></tr>
        </tbody>
      </table>
    </div>
    <AppPagination :page="page" :size="size" :total="total" @update:page="p=>{page=p;load()}"/>
    <AppModal :visible="showModal" :title="editId?'编辑角色':'新增角色'" @update:visible="showModal=$event">
      <div class="space-y-4">
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">角色名称 <span class="text-red-500">*</span></label>
          <input v-model="form.roleName" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
        </div>
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">权限字符 <span class="text-red-500">*</span></label>
          <input v-model="form.roleKey" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
        </div>
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">数据范围</label>
          <select v-model="form.dataScope" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] bg-white transition">
            <option v-for="o in DATA_SCOPE_OPTIONS" :key="o.value" :value="o.value">{{o.label}}</option>
          </select>
        </div>
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">状态</label>
          <select v-model="form.status" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] bg-white transition">
            <option :value="1">正常</option><option :value="0">禁用</option>
          </select>
        </div>
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">备注</label>
          <textarea v-model="form.remark" rows="3" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"></textarea>
        </div>
      </div>
      <template #footer>
        <button @click="showModal=false" class="border border-gray-300 hover:bg-gray-50 text-gray-600 text-sm px-4 py-1.5 rounded-md transition">取消</button>
        <button @click="handleSave" class="bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm transition active:scale-95">确定</button>
      </template>
    </AppModal>

    <!-- Delete Confirm Dialog -->
    <ConfirmDialog :visible="delVisible" title="删除确认" :message="delMessage" type="warning"
      confirmText="确认删除" @update:visible="delVisible=$event" @confirm="doDelete"/>
    <!-- Alert Dialog -->
    <ConfirmDialog :visible="alertVisible" title="提示" :message="alertMessage" type="info"
      confirmText="知道了" :showCancel="false" @update:visible="alertVisible=$event"/>
    <!-- User Assignment Modal -->
    <AppModal :visible="showUserModal" :title="'分配用户 - '+(selectedRole?.roleName||'')" @update:visible="showUserModal=$event" widthClass="max-w-xl">
      <div class="space-y-3">
        <input v-model="userKeyword" @input="loadAllUsers" placeholder="搜索用户"
          class="w-full border border-gray-300 rounded-md px-3 py-1.5 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
        <div class="max-h-72 overflow-y-auto border border-gray-200 rounded">
          <div v-for="u in allUsers" :key="u.id"
            @click="toggleUser(u.id)"
            class="flex items-center gap-2 px-3 py-2 hover:bg-gray-50 cursor-pointer transition border-b border-gray-100">
            <input type="checkbox" :checked="assignedUserIds.has(u.id)" class="rounded text-[#233948] focus:ring-[#233948]"/>
            <span class="text-sm text-gray-700">{{u.username}}</span>
            <span class="text-xs text-gray-400">({{u.nickname||'-'}})</span>
          </div>
          <div v-if="!allUsers.length" class="py-8 text-center text-gray-400 text-sm">暂无用户</div>
        </div>
        <div class="text-xs text-gray-500">已选 {{assignedUserIds.size}} 人</div>
      </div>
      <template #footer>
        <button @click="showUserModal=false" class="border border-gray-300 hover:bg-gray-50 text-gray-600 text-sm px-4 py-1.5 rounded-md transition">取消</button>
        <button @click="saveAssignUsers" class="bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm transition">保存</button>
      </template>
    </AppModal>
  </div>
</template>

<script setup lang="ts">
import {ref,onMounted} from 'vue'
import {getRolePage,createRole,updateRole,deleteRole,getRoleUsers,assignRoleUsers} from '../../api/role'
import {getUserPage} from '../../api/user'
import {getStatusInfo,DATA_SCOPE_OPTIONS} from '../../utils'
import AppModal from '../../components/AppModal.vue'
import AppPagination from '../../components/AppPagination.vue'
import ConfirmDialog from '../../components/ConfirmDialog.vue'
const delVisible=ref(false);const delMessage=ref('');const pendingDel=ref<any>(null)
const alertVisible=ref(false);const alertMessage=ref('')
function showAlert(msg:string){alertMessage.value=msg;alertVisible.value=true}
const list=ref<any[]>([]);const page=ref(1);const size=ref(10);const total=ref(0)
const keyword=ref('');const showModal=ref(false);const editId=ref(0)
const showUserModal=ref(false);const selectedRole=ref<any>(null);const allUsers=ref<any[]>([]);const assignedUserIds=ref(new Set<number>());const userKeyword=ref('')
const form=ref<any>({roleName:'',roleKey:'',dataScope:1,status:1,remark:''})
function getDataScope(v:number){return DATA_SCOPE_OPTIONS.find(o=>o.value===v)?.label||'-'}
async function load(){const r:any=await getRolePage(page.value,size.value,keyword.value);if(r.code===200){list.value=r.data.items||[];total.value=r.data.total}}
async function loadAllUsers(){
  const r:any=await getUserPage(1,999,userKeyword.value)
  if(r.code===200)allUsers.value=r.data.items||[]
}
async function openAssignUsers(r:any){
  selectedRole.value=r;showUserModal.value=true
  assignedUserIds.value=new Set()
  await loadAllUsers()
  const r2:any=await getRoleUsers(r.id)
  if(r2.code===200)assignedUserIds.value=new Set(r2.data||[])
}
function toggleUser(id:number){
  if(assignedUserIds.value.has(id))assignedUserIds.value.delete(id)
  else assignedUserIds.value.add(id)
  assignedUserIds.value=new Set(assignedUserIds.value)
}
async function saveAssignUsers(){
  if(!selectedRole.value)return
  const r:any=await assignRoleUsers(selectedRole.value.id,[...assignedUserIds.value])
  if(r.code===200)showUserModal.value=false
}
function search(){page.value=1;load()}
function openAdd(){editId.value=0;form.value={roleName:'',roleKey:'',dataScope:1,status:1,remark:''};showModal.value=true}
function openEdit(r:any){editId.value=r.id;form.value={...r};showModal.value=true}
async function handleSave(){
  if(!form.value.roleName||!form.value.roleKey){showAlert('请填写角色名称和权限字符');return}
  if(editId.value){
    const r:any=await updateRole(editId.value,form.value);if(r.code===200){showModal.value=false;load()}
  }else{
    const r:any=await createRole(form.value);if(r.code===200){showModal.value=false;load()}
  }
}
async function handleDel(r:any){
  pendingDel.value=r
  delMessage.value='确认删除角色「'+r.roleName+'」吗？删除后不可恢复。'
  delVisible.value=true
}
async function doDelete(){
  if(!pendingDel.value)return
  const res:any=await deleteRole(pendingDel.value.id);if(res.code===200)load()
  pendingDel.value=null
}
onMounted(load)
</script>
