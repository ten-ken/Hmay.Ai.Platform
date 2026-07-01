export interface SysUser {
  id:number; username:string; nickname:string; email:string; phone:string; avatar:string; status:number; deptId:number; createTime:string;
}
export interface SysRole {
  id:number; roleName:string; roleKey:string; roleSort:number; dataScope:number; status:number; remark:string; createTime:string;
}
export interface SysDept {
  id:number; parentId:number; deptName:string; orderNum:number; leader:string; phone:string; status:number; children:SysDept[];
}
export interface SysMenu {
  id:number; parentId:number; menuName:string; menuType:number; path:string; component:string; perms:string; icon:string; orderNum:number; status:number; children:SysMenu[];
}
export interface SysDictType {
  id:number; dictName:string; dictType:string; status:number; remark:string; createTime:string;
}
export interface SysDictData {
  id:number; dictType:string; dictLabel:string; dictValue:string; dictSort:number; status:number; remark:string;
}
export interface BizOrder {
  id:number; orderNo:string; userId:number; productName:string;
  quantity:number; amount:number; status:number; remark:string;
  createTime:string; updateTime:string;
}
export interface BizOrderVO {
  id:number; orderNo:string; userId:number; userName:string; productName:string;
  quantity:number; amount:number; status:number; remark:string;
  createTime:string; updateTime:string;
}
export interface PageResult<T> {
  total:number; rows:T[];
}
export interface ApiResult<T> {
  code:number; msg:string; data:T;
}