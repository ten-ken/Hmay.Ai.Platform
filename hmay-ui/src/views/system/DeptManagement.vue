<template>
  <div class="bg-white rounded-lg shadow-sm p-4">
    <div class="flex items-center gap-3 mb-4 flex-wrap">
      <input v-model="keyword" @keyup.enter="search" placeholder="机构名称"
        class="border border-gray-300 rounded-md px-3 py-1.5 text-sm w-56 focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
      <button @click="search" class="bg-gradient-to-b from-orange-500 to-orange-600 hover:from-orange-600 hover:to-orange-700 text-white text-sm px-4 py-1.5 rounded-md shadow-sm transition active:scale-95">查询</button>
      <button @click="keyword='';search()" class="border border-gray-300 hover:bg-gray-50 text-gray-600 text-sm px-4 py-1.5 rounded-md transition">重置</button>
      <button @click="openAdd(0)" v-permission="'system:dept:create'" class="ml-auto bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm flex items-center gap-1 transition active:scale-95"><span class="text-base leading-none">+</span> 新增</button>
    </div>
    <div class="overflow-auto border border-gray-200 rounded">
      <table class="w-full text-sm">
        <thead><tr class="bg-gray-50 text-gray-600 border-b">
          <th class="py-2.5 px-3 text-left font-medium">机构名称</th>
          <th class="py-2.5 px-3 text-left font-medium">负责人</th>
          <th class="py-2.5 px-3 text-left font-medium">联系电话</th>
          <th class="py-2.5 px-3 text-center font-medium">排序</th>
          <th class="py-2.5 px-3 text-center font-medium">状态</th>
          <th class="py-2.5 px-3 text-center font-medium">操作</th>
        </tr></thead>
        <tbody>
          <tr v-for="r in flatList" :key="r.id" class="border-b border-gray-100 hover:bg-gray-50 transition">
            <td class="py-2.5 px-3 text-gray-800">
              <span :style="{paddingLeft:(r._level*20)+'px'}" class="inline-flex items-center gap-1">
                <span v-if="r._hasChild" @click.stop="toggleExpand(r.id)" class="text-gray-400 text-xs cursor-pointer hover:text-[#233948] transition-transform" :class="expandedIds.has(r.id)?'rotate-90':''">&#9654;</span>
                <span v-else class="text-gray-300 text-xs">&#9679;</span>
                {{r.deptName}}
              </span>
            </td>
            <td class="py-2.5 px-3 text-gray-600">{{r.leader||'-'}}</td>
            <td class="py-2.5 px-3 text-gray-600">{{r.phone||'-'}}</td>
            <td class="py-2.5 px-3 text-center text-gray-500">{{r.orderNum}}</td>
            <td class="py-2.5 px-3 text-center">
              <span :class="getStatusInfo(r.status).color" class="inline-block px-2 py-0.5 rounded text-xs">{{getStatusInfo(r.status).label}}</span>
            </td>
            <td class="py-2.5 px-3 text-center whitespace-nowrap">
              <button @click="openAdd(r.id)" v-permission="'system:dept:create'" class="text-[#233948] hover:text-[#4d6b80] text-xs mr-3">新增</button>
              <button @click="openEdit(r)" v-permission="'system:dept:update'" class="text-[#233948] hover:text-[#4d6b80] text-xs mr-3">编辑</button>
              <button @click="handleDel(r)" v-permission="'system:dept:delete'" class="text-red-500 hover:text-red-700 text-xs">删除</button>
            </td>
          </tr>
          <tr v-if="!flatList.length"><td colspan="6" class="py-12 text-center text-gray-400">暂无数据</td></tr>
        </tbody>
      </table>
    </div>
    <AppModal :visible="showModal" :title="editId?'编辑机构':'新增机构'" @update:visible="showModal=$event">
      <div class="space-y-4">
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">上级机构</label>
          <select v-model="form.parentId" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] bg-white transition">
            <option :value="0">顶级机构</option>
            <option v-for="d in flatDepts" :key="d.id" :value="d.id">{{'　'.repeat(d._level)+d.deptName}}</option>
          </select>
        </div>
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">机构名称 <span class="text-red-500">*</span></label>
          <input v-model="form.deptName" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
        </div>
        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="block text-sm text-gray-600 mb-1.5">负责人</label>
            <input v-model="form.leader" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
          </div>
          <div>
            <label class="block text-sm text-gray-600 mb-1.5">联系电话</label>
            <input v-model="form.phone" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
          </div>
        </div>
        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="block text-sm text-gray-600 mb-1.5">排序</label>
            <input v-model.number="form.orderNum" type="number" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
          </div>
          <div>
            <label class="block text-sm text-gray-600 mb-1.5">状态</label>
            <select v-model="form.status" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] bg-white transition">
              <option :value="1">正常</option><option :value="0">禁用</option>
            </select>
          </div>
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
  </div>
</template>

<script setup lang="ts">
import {ref,computed,onMounted} from 'vue'
import {getDeptTree,createDept,updateDept,deleteDept} from '../../api/dept'
import {getStatusInfo} from '../../utils'
import AppModal from '../../components/AppModal.vue'
import ConfirmDialog from '../../components/ConfirmDialog.vue'
const delVisible=ref(false);const delMessage=ref('');const pendingDel=ref<any>(null)
const alertVisible=ref(false);const alertMessage=ref('')
function showAlert(msg:string){alertMessage.value=msg;alertVisible.value=true}
const tree=ref<any[]>([])
const expandedIds=ref(new Set<number>())
const keyword=ref('');const showModal=ref(false);const editId=ref(0)
const form=ref<any>({parentId:0,deptName:'',leader:'',phone:'',orderNum:1,status:1})
function flatten(nodes:any[],level=0):any[]{
  const result:any[]=[]
  for(const n of nodes){
    result.push({...n,_level:level,_hasChild:!!(n.children&&n.children.length)})
    if(n.children&&n.children.length)result.push(...flatten(n.children,level+1))
  }
  return result
}
function toggleExpand(id:number){
  if(expandedIds.value.has(id)) expandedIds.value.delete(id)
  else expandedIds.value.add(id)
  expandedIds.value = new Set(expandedIds.value)
}
const flatDepts=computed(()=>flatten(tree.value))
const flatList=computed(()=>{
  function flattenFiltered(nodes:any[],level=0):any[]{
    const result:any[]=[]
    for(const n of nodes){
      result.push({...n,_level:level,_hasChild:!!(n.children&&n.children.length)})
      if(n.children&&n.children.length&&expandedIds.value.has(n.id)){
        result.push(...flattenFiltered(n.children,level+1))
      }
    }
    return result
  }
  let all=flattenFiltered(tree.value)
  if(keyword.value){
    const k=keyword.value.toLowerCase()
    all=all.filter(d=>d.deptName.toLowerCase().includes(k))
  }
  return all
})
async function loadData(){const r:any=await getDeptTree();if(r.code===200){tree.value=r.data;autoExpand(r.data)}}
const load=loadData
function autoExpand(nodes:any[]){for(const n of nodes){expandedIds.value.add(n.id);if(n.children)autoExpand(n.children)}}
async function search(){loadData()}
function openAdd(parentId:number){editId.value=0;form.value={parentId,deptName:'',leader:'',phone:'',orderNum:1,status:1};showModal.value=true}
function openEdit(r:any){editId.value=r.id;form.value={parentId:r.parentId,deptName:r.deptName,leader:r.leader,phone:r.phone,orderNum:r.orderNum,status:r.status};showModal.value=true}
async function handleSave(){
  if(!form.value.deptName){showAlert('请填写机构名称');return}
  if(editId.value){
    const r:any=await updateDept(editId.value,form.value);if(r.code===200){showModal.value=false;load()}
  }else{
    const r:any=await createDept(form.value);if(r.code===200){showModal.value=false;load()}
  }
}
async function handleDel(r:any){
  pendingDel.value=r
  delMessage.value='确认删除机构「'+r.deptName+'」吗？删除后不可恢复。'
  delVisible.value=true
}
async function doDelete(){
  if(!pendingDel.value)return
  const res:any=await deleteDept(pendingDel.value.id);if(res.code===200)load()
  pendingDel.value=null
}
onMounted(async()=>{const r:any=await getDeptTree();if(r.code===200){tree.value=r.data;autoExpand(r.data)}})
</script>
