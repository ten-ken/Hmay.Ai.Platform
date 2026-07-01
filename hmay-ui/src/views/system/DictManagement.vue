<template>
  <div class="flex gap-4 h-full">
    <!-- Left: Dict Types -->
    <div class="w-1/2 bg-white rounded-lg shadow-sm p-4 flex flex-col">
      <div class="flex items-center gap-3 mb-4 flex-wrap">
        <input v-model="keyword" @keyup.enter="search" placeholder="字典名称 / 类型"
          class="border border-gray-300 rounded-md px-3 py-1.5 text-sm flex-1 min-w-[180px] focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
        <button @click="search" class="bg-gradient-to-b from-orange-500 to-orange-600 hover:from-orange-600 hover:to-orange-700 text-white text-sm px-4 py-1.5 rounded-md shadow-sm transition active:scale-95">查询</button>
        <button @click="openAddType" v-permission="'system:dict:create'" class="bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm flex items-center gap-1 transition active:scale-95"><span class="text-base leading-none">+</span> 新增</button>
      </div>
      <div class="flex-1 overflow-auto border border-gray-200 rounded">
        <table class="w-full text-sm">
          <thead><tr class="bg-gray-50 text-gray-600 border-b">
            <th class="py-2.5 px-3 text-left font-medium">序号</th>
            <th class="py-2.5 px-3 text-left font-medium">字典名称</th>
            <th class="py-2.5 px-3 text-left font-medium">字典类型</th>
            <th class="py-2.5 px-3 text-center font-medium">状态</th>
            <th class="py-2.5 px-3 text-center font-medium">操作</th>
          </tr></thead>
          <tbody>
            <tr v-for="(r,idx) in list" :key="r.id" @click="selectType(r)"
              :class="selType&&selType.id===r.id?'bg-[#e1e7eb]':'hover:bg-gray-50'"
              class="border-b border-gray-100 transition cursor-pointer">
              <td class="py-2.5 px-3 text-gray-500">{{(page-1)*size+idx+1}}</td>
              <td class="py-2.5 px-3 text-gray-800">{{r.dictName}}</td>
              <td class="py-2.5 px-3 text-[#233948]">{{r.dictType}}</td>
              <td class="py-2.5 px-3 text-center">
                <span :class="getStatusInfo(r.status).color" class="inline-block px-2 py-0.5 rounded text-xs">{{getStatusInfo(r.status).label}}</span>
              </td>
              <td class="py-2.5 px-3 text-center">
                <button @click.stop="openEditType(r)" class="text-[#233948] hover:text-[#4d6b80] text-xs">编辑</button>
              </td>
            </tr>
            <tr v-if="!list.length"><td colspan="5" class="py-12 text-center text-gray-400">暂无数据</td></tr>
          </tbody>
        </table>
      </div>
      <AppPagination :page="page" :size="size" :total="total" @update:page="p=>{page=p;loadTypes()}"/>
    </div>

    <!-- Right: Dict Data -->
    <div class="w-1/2 bg-white rounded-lg shadow-sm p-4 flex flex-col">
      <div class="flex items-center justify-between mb-4">
        <h3 class="text-sm font-semibold text-[#233948] flex items-center gap-2">
          <span class="w-1 h-4 bg-[#233948] rounded"></span>
          {{selType?selType.dictName+' 字典项':'请选择左侧字典类型'}}
        </h3>
        <button v-if="selType" @click="openAddData" v-permission="'system:dict:create'" class="bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm flex items-center gap-1 transition active:scale-95"><span class="text-base leading-none">+</span> 新增</button>
      </div>
      <div class="flex-1 overflow-auto border border-gray-200 rounded">
        <table class="w-full text-sm">
          <thead><tr class="bg-gray-50 text-gray-600 border-b">
            <th class="py-2.5 px-3 text-left font-medium">序号</th>
            <th class="py-2.5 px-3 text-left font-medium">字典标签</th>
            <th class="py-2.5 px-3 text-left font-medium">字典键值</th>
            <th class="py-2.5 px-3 text-center font-medium">排序</th>
            <th class="py-2.5 px-3 text-center font-medium">状态</th>
          </tr></thead>
          <tbody>
            <tr v-for="(r,idx) in dataList" :key="r.id" class="border-b border-gray-100 hover:bg-gray-50 transition">
              <td class="py-2.5 px-3 text-gray-500">{{idx+1}}</td>
              <td class="py-2.5 px-3 text-gray-800">{{r.dictLabel}}</td>
              <td class="py-2.5 px-3 text-gray-600">{{r.dictValue}}</td>
              <td class="py-2.5 px-3 text-center text-gray-500">{{r.dictSort}}</td>
              <td class="py-2.5 px-3 text-center">
                <span :class="getStatusInfo(r.status).color" class="inline-block px-2 py-0.5 rounded text-xs">{{getStatusInfo(r.status).label}}</span>
              </td>
            </tr>
            <tr v-if="!dataList.length"><td colspan="5" class="py-12 text-center text-gray-400">{{selType?'暂无数据':'请选择左侧字典类型'}}</td></tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Type Modal -->
    <AppModal :visible="showTypeModal" :title="editTypeId?'编辑字典类型':'新增字典类型'" @update:visible="showTypeModal=$event">
      <div class="space-y-4">
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">字典名称 <span class="text-red-500">*</span></label>
          <input v-model="typeForm.dictName" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
        </div>
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">字典类型 <span class="text-red-500">*</span></label>
          <input v-model="typeForm.dictType" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
        </div>
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">状态</label>
          <select v-model="typeForm.status" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] bg-white transition">
            <option :value="1">正常</option><option :value="0">禁用</option>
          </select>
        </div>
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">备注</label>
          <textarea v-model="typeForm.remark" rows="3" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"></textarea>
        </div>
      </div>
      <template #footer>
        <button @click="showTypeModal=false" class="border border-gray-300 hover:bg-gray-50 text-gray-600 text-sm px-4 py-1.5 rounded-md transition">取消</button>
        <button @click="handleSaveType" class="bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm transition active:scale-95">确定</button>
      </template>
    </AppModal>

    <!-- Data Modal -->
    <AppModal :visible="showDataModal" title="新增字典项" @update:visible="showDataModal=$event">
      <div class="space-y-4">
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">字典标签 <span class="text-red-500">*</span></label>
          <input v-model="dataForm.dictLabel" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
        </div>
        <div>
          <label class="block text-sm text-gray-600 mb-1.5">字典键值 <span class="text-red-500">*</span></label>
          <input v-model="dataForm.dictValue" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
        </div>
        <div class="grid grid-cols-2 gap-3">
          <div>
            <label class="block text-sm text-gray-600 mb-1.5">排序</label>
            <input v-model.number="dataForm.dictSort" type="number" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
          </div>
          <div>
            <label class="block text-sm text-gray-600 mb-1.5">状态</label>
            <select v-model="dataForm.status" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] bg-white transition">
              <option :value="1">正常</option><option :value="0">禁用</option>
            </select>
          </div>
        </div>
      </div>
      <template #footer>
        <button @click="showDataModal=false" class="border border-gray-300 hover:bg-gray-50 text-gray-600 text-sm px-4 py-1.5 rounded-md transition">取消</button>
        <button @click="handleSaveData" class="bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm transition active:scale-95">确定</button>
      </template>
    </AppModal>

    <!-- Alert Dialog -->
    <ConfirmDialog :visible="alertVisible" title="提示" :message="alertMessage" type="info"
      confirmText="知道了" :showCancel="false" @update:visible="alertVisible=$event"/>
  </div>
</template>

<script setup lang="ts">
import {ref,onMounted} from 'vue'
import {getDictTypePage,getDictData,createDictType,createDictData} from '../../api/dict'
import {getStatusInfo} from '../../utils'
import AppModal from '../../components/AppModal.vue'
import AppPagination from '../../components/AppPagination.vue'
import ConfirmDialog from '../../components/ConfirmDialog.vue'
const alertVisible=ref(false);const alertMessage=ref('')
function showAlert(msg:string){alertMessage.value=msg;alertVisible.value=true}
const list=ref<any[]>([]);const page=ref(1);const size=ref(10);const total=ref(0)
const keyword=ref('')
const selType=ref<any>(null)
const dataList=ref<any[]>([])
const showTypeModal=ref(false);const editTypeId=ref(0)
const typeForm=ref<any>({dictName:'',dictType:'',status:1,remark:''})
const showDataModal=ref(false)
const dataForm=ref<any>({dictLabel:'',dictValue:'',dictSort:1,status:1})
async function loadTypes(){const r:any=await getDictTypePage(page.value,size.value,keyword.value);if(r.code===200){list.value=r.data.items||[];total.value=r.data.total}}
function search(){page.value=1;loadTypes()}
async function selectType(t:any){selType.value=t;const r:any=await getDictData(t.dictType);if(r.code===200)dataList.value=r.data}
function openAddType(){editTypeId.value=0;typeForm.value={dictName:'',dictType:'',status:1,remark:''};showTypeModal.value=true}
function openEditType(r:any){editTypeId.value=r.id;typeForm.value={...r};showTypeModal.value=true}
async function handleSaveType(){
  if(!typeForm.value.dictName||!typeForm.value.dictType){showAlert('请填写字典名称和类型');return}
  const r:any=await createDictType(typeForm.value);if(r.code===200){showTypeModal.value=false;loadTypes()}
}
function openAddData(){dataForm.value={dictLabel:'',dictValue:'',dictSort:1,status:1};showDataModal.value=true}
async function handleSaveData(){
  if(!dataForm.value.dictLabel||!dataForm.value.dictValue){showAlert('请填写字典标签和键值');return}
  const r:any=await createDictData({...dataForm.value,dictType:selType.value.dictType});if(r.code===200){showDataModal.value=false;selectType(selType.value)}
}
onMounted(loadTypes)
</script>
