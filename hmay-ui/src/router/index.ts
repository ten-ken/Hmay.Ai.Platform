import {createRouter,createWebHistory} from 'vue-router'
import {useAuthStore} from '../stores/auth'
import MainLayout from '../layout/MainLayout.vue'
import LoginView from '../views/LoginView.vue'

const routes=[
  {path:'/login',component:LoginView},
  {path:'/',component:MainLayout,redirect:'/workbench',children:[
    {path:'workbench',component:()=>import('../views/Workbench.vue'),meta:{title:'工作台'}},
    {path:'biz/order',component:()=>import('../views/biz/OrderManagement.vue'),meta:{title:'订单管理'}},
    {path:'biz/aichat',component:()=>import('../views/biz/AiChat.vue'),meta:{title:'AI智能客服'}},
    {path:'system/user',component:()=>import('../views/system/UserManagement.vue'),meta:{title:'账号管理'}},
    {path:'system/role',component:()=>import('../views/system/RoleManagement.vue'),meta:{title:'角色管理'}},
    {path:'system/dept',component:()=>import('../views/system/DeptManagement.vue'),meta:{title:'机构管理'}},
    {path:'system/menu',component:()=>import('../views/system/MenuManagement.vue'),meta:{title:'菜单管理'}},
    {path:'system/dict',component:()=>import('../views/system/DictManagement.vue'),meta:{title:'字典管理'}},
    {path:'system/position',component:()=>import('../views/Placeholder.vue'),meta:{title:'职位管理'}},
    {path:'profile',component:()=>import('../views/Placeholder.vue'),meta:{title:'个人中心'}},
    {path:'notice',component:()=>import('../views/Placeholder.vue'),meta:{title:'通知公告'}},
    {path:'dev',component:()=>import('../views/Placeholder.vue'),meta:{title:'二次开发'}},
    {path:'log',component:()=>import('../views/Placeholder.vue'),meta:{title:'日志管理'}},
    {path:'help',component:()=>import('../views/Placeholder.vue'),meta:{title:'帮助文档'}}
  ]},
  {path:'/:pathMatch(.*)*',redirect:'/workbench'}
]

const router=createRouter({history:createWebHistory(),routes})
router.beforeEach((to,from,next)=>{
  const auth=useAuthStore()
  if(to.path==='/login'){next();return}
  if(!auth.token){next('/login');return}
  // Load user info on page refresh if not yet loaded
  if(!auth.user){
    auth.loadUserInfo()
  }
  next()
})
export default router
