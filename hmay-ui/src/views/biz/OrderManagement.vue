<template>
  <div class="bg-white rounded-lg shadow-sm p-4">
    <!-- Search bar -->
    <div class="flex items-center gap-3 mb-4 flex-wrap">
      <input v-model="keyword" @keyup.enter="search" placeholder="订单编号 / 收货人"
        class="border border-gray-300 rounded-md px-3 py-1.5 text-sm w-56 focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
      <select v-model="statusFilter" class="border border-gray-300 rounded-md px-3 py-1.5 text-sm bg-white focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition">
        <option :value="undefined">全部状态</option>
        <option v-for="o in ORDER_STATUS_OPTIONS" :key="o.value" :value="o.value">{{o.label}}</option>
      </select>
      <button @click="search" class="bg-gradient-to-b from-orange-500 to-orange-600 hover:from-orange-600 hover:to-orange-700 text-white text-sm px-4 py-1.5 rounded-md shadow-sm transition active:scale-95">查询</button>
      <button @click="keyword='';statusFilter=undefined;search()" class="border border-gray-300 hover:bg-gray-50 text-gray-600 text-sm px-4 py-1.5 rounded-md transition">重置</button>
      <button @click="openAdd" class="ml-auto bg-gradient-to-b from-[#3d5567] to-[#233948] hover:from-[#4d6b80] hover:to-[#324453] text-white text-sm px-4 py-1.5 rounded-md shadow-sm flex items-center gap-1 transition active:scale-95"><span class="text-base leading-none">+</span> 新增</button>
    </div>

    <!-- Table -->
    <div class="overflow-auto border border-gray-200 rounded">
      <table class="w-full text-sm">
        <thead><tr class="bg-gray-50 text-gray-600 border-b">
          <th class="py-2.5 px-3 text-left font-medium">序号</th>
          <th class="py-2.5 px-3 text-left font-medium">订单编号</th>
          <th class="py-2.5 px-3 text-left font-medium">收货人</th>
          <th class="py-2.5 px-3 text-left font-medium">联系电话</th>
          <th class="py-2.5 px-3 text-right font-medium">金额</th>
          <th class="py-2.5 px-3 text-center font-medium">状态</th>
          <th class="py-2.5 px-3 text-left font-medium">下单时间</th>
          <th class="py-2.5 px-3 text-center font-medium">操作</th>
        </tr></thead>
        <tbody>
          <tr v-for="(r,idx) in list" :key="r.id" class="border-b border-gray-100 hover:bg-gray-50 transition">
            <td class="py-2.5 px-3 text-gray-500">{{(page-1)*size+idx+1}}</td>
            <td class="py-2.5 px-3 text-gray-800 font-mono text-xs">{{r.orderNo}}</td>
            <td class="py-2.5 px-3 text-gray-800">{{r.receiverName}}</td>
            <td class="py-2.5 px-3 text-gray-600">{{r.receiverPhone}}</td>
            <td class="py-2.5 px-3 text-right text-gray-800 font-medium">¥{{Number(r.totalAmount||0).toFixed(2)}}</td>
            <td class="py-2.5 px-3 text-center">
              <span :class="getOrderStatusInfo(r.status).color" class="inline-block px-2 py-0.5 rounded text-xs">{{r.statusText||getOrderStatusInfo(r.status).label}}</span>
            </td>
            <td class="py-2.5 px-3 text-gray-500 text-xs">{{formatTime(r.createdAt)}}</td>
            <td class="py-2.5 px-3 text-center whitespace-nowrap">
              <button @click="openEdit(r)" class="text-[#233948] hover:text-[#4d6b80] text-xs mr-3">{{editId===r.id?'':'编辑'}}</button>
              <button @click="handleDel(r)" class="text-red-500 hover:text-red-700 text-xs">删除</button>
            </td>
          </tr>
          <tr v-if="!list.length"><td colspan="8" class="py-12 text-center text-gray-400">暂无数据</td></tr>
        </tbody>
      </table>
    </div>

    <AppPagination :page="page" :size="size" :total="total" @update:page="p=>{page=p;load()}"/>

    <!-- Add/Edit Modal -->
    <AppModal :visible="showModal" :title="editId?'编辑订单状态':'新增订单'" @update:visible="showModal=$event">
      <div class="space-y-4">
        <!-- 新增模式：收货信息 + 商品 -->
        <template v-if="!editId">
          <div class="grid grid-cols-2 gap-4">
            <div>
              <label class="block text-sm text-gray-600 mb-1.5">收货人 <span class="text-red-500">*</span></label>
              <input v-model="form.receiverName" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
            </div>
            <div>
              <label class="block text-sm text-gray-600 mb-1.5">联系电话 <span class="text-red-500">*</span></label>
              <input v-model="form.receiverPhone" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
            </div>
          </div>
          <div>
            <label class="block text-sm text-gray-600 mb-1.5">收货地址 <span class="text-red-500">*</span></label>
            <input v-model="form.receiverAddress" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
          </div>
          <div class="grid grid-cols-3 gap-4">
            <div>
              <label class="block text-sm text-gray-600 mb-1.5">商品名称 <span class="text-red-500">*</span></label>
              <input v-model="form.productName" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
            </div>
            <div>
              <label class="block text-sm text-gray-600 mb-1.5">数量</label>
              <input v-model.number="form.quantity" type="number" min="1" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
            </div>
            <div>
              <label class="block text-sm text-gray-600 mb-1.5">单价 (¥)</label>
              <input v-model.number="form.unitPrice" type="number" step="0.01" min="0" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] transition"/>
            </div>
          </div>
          <div>
            <label class="block text-sm text-gray-600 mb-1.5">支付方式</label>
            <select v-model.number="form.paymentMethod" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] bg-white transition">
              <option :value="1">微信支付</option>
              <option :value="2">支付宝</option>
              <option :value="3">银行卡</option>
            </select>
          </div>
        </template>
        <!-- 编辑模式：只更新状态 -->
        <template v-else>
          <div class="text-sm text-gray-500 bg-gray-50 rounded p-3 mb-2">
            订单号：<span class="font-mono text-gray-800">{{list.find(x=>x.id===editId)?.orderNo}}</span>
          </div>
          <div>
            <label class="block text-sm text-gray-600 mb-1.5">订单状态 <span class="text-red-500">*</span></label>
            <select v-model.number="form.status" class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#233948]/20 focus:border-[#233948] bg-white transition">
              <option v-for="o in ORDER_STATUS_OPTIONS" :key="o.value" :value="o.value">{{o.label}}</option>
            </select>
          </div>
        </template>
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

    <!-- Delete Confirm -->
    <ConfirmDialog :visible="delVisible" title="删除确认" :message="delMessage" type="warning"
      confirmText="确认删除" @update:visible="delVisible=$event" @confirm="doDelete"/>
    <!-- Alert -->
    <ConfirmDialog :visible="alertVisible" title="提示" :message="alertMessage" type="info"
      confirmText="知道了" :showCancel="false" @update:visible="alertVisible=$event"/>
  </div>
</template>

<script setup lang="ts">
import {ref,onMounted} from 'vue'
import {getOrderPage,createOrder,updateOrderStatus,deleteOrder} from '../../api/order'
import {ORDER_STATUS_OPTIONS,getOrderStatusInfo} from '../../utils'
import AppModal from '../../components/AppModal.vue'
import AppPagination from '../../components/AppPagination.vue'
import ConfirmDialog from '../../components/ConfirmDialog.vue'

const list=ref<any[]>([]);const page=ref(1);const size=ref(10);const total=ref(0)
const keyword=ref('');const statusFilter=ref<number|undefined>(undefined)
const showModal=ref(false);const editId=ref(0)
const delVisible=ref(false);const delMessage=ref('');const pendingDel=ref<any>(null)
const alertVisible=ref(false);const alertMessage=ref('')
function showAlert(msg:string){alertMessage.value=msg;alertVisible.value=true}
const form=ref<any>({receiverName:'',receiverPhone:'',receiverAddress:'',paymentMethod:1,remark:'',productName:'',quantity:1,unitPrice:0})

function formatTime(t?:string){if(!t)return '-';try{return new Date(t).toLocaleString('zh-CN',{hour12:false})}catch{return t}}

async function load(){
  const r:any=await getOrderPage(page.value,size.value,keyword.value,statusFilter.value)
  if(r.code===200){list.value=r.data.items||[];total.value=r.data.total}
}
function search(){page.value=1;load()}
function openAdd(){
  editId.value=0
  form.value={receiverName:'',receiverPhone:'',receiverAddress:'',paymentMethod:1,remark:'',productName:'',quantity:1,unitPrice:0}
  showModal.value=true
}
function openEdit(r:any){
  editId.value=r.id
  form.value={receiverName:r.receiverName||'',receiverPhone:r.receiverPhone||'',receiverAddress:r.receiverAddress||'',paymentMethod:r.paymentMethod||1,remark:r.remark||'',productName:r.items&&r.items[0]?r.items[0].productName:'',quantity:r.items&&r.items[0]?r.items[0].quantity:1,unitPrice:r.items&&r.items[0]?r.items[0].unitPrice:0,status:r.status}
  showModal.value=true
}
async function handleSave(){
  if(editId.value){
    // 编辑：只更新状态（后端无全字段更新接口）
    if(form.value.status===undefined){showAlert('请选择订单状态');return}
    const r:any=await updateOrderStatus(editId.value,form.value.status)
    if(r.code===200){showModal.value=false;load()}
  }else{
    if(!form.value.productName){showAlert('请填写商品名称');return}
    if(!form.value.receiverName){showAlert('请填写收货人');return}
    if(!form.value.receiverPhone){showAlert('请填写联系电话');return}
    if(!form.value.receiverAddress){showAlert('请填写收货地址');return}
    const payload={
      receiverName:form.value.receiverName,
      receiverPhone:form.value.receiverPhone,
      receiverAddress:form.value.receiverAddress,
      paymentMethod:form.value.paymentMethod,
      remark:form.value.remark,
      items:[{productName:form.value.productName,quantity:Number(form.value.quantity),unitPrice:Number(form.value.unitPrice),totalPrice:Number(form.value.quantity)*Number(form.value.unitPrice)}]
    }
    const r:any=await createOrder(payload)
    if(r.code===200){showModal.value=false;load()}
  }
}
async function handleDel(r:any){
  pendingDel.value=r
  delMessage.value='确认删除订单「'+r.orderNo+'」吗？删除后不可恢复。'
  delVisible.value=true
}
async function doDelete(){
  if(!pendingDel.value)return
  const res:any=await deleteOrder(pendingDel.value.id)
  if(res.code===200)load()
  pendingDel.value=null
}
onMounted(load)
</script>
