export const STATUS_OPTIONS=[
  {label:'正常',value:1,color:'bg-green-100 text-green-700'},
  {label:'禁用',value:0,color:'bg-red-100 text-red-700'}
]
export function getStatusInfo(v:number){return STATUS_OPTIONS.find(o=>o.value===v)||STATUS_OPTIONS[0]}

export const GENDER_OPTIONS=[
  {label:'男',value:1,color:'bg-green-100 text-green-700'},
  {label:'女',value:2,color:'bg-pink-100 text-pink-700'},
  {label:'未知',value:0,color:'bg-gray-100 text-gray-600'}
]
export function getGenderInfo(v:number){return GENDER_OPTIONS.find(o=>o.value===v)||GENDER_OPTIONS[2]}

export const DATA_SCOPE_OPTIONS=[
  {label:'全部数据',value:1},
  {label:'自定义数据',value:2},
  {label:'本部门数据',value:3},
  {label:'本部门及以下数据',value:4},
  {label:'仅本人数据',value:5}
]

export const MENU_TYPE_OPTIONS=[
  {label:'目录',value:1},
  {label:'菜单',value:2},
  {label:'按钮',value:3}
]

export const ORDER_STATUS_OPTIONS=[
  {label:'待支付',value:0,color:'bg-yellow-100 text-yellow-700'},
  {label:'已支付',value:1,color:'bg-blue-100 text-blue-700'},
  {label:'已发货',value:2,color:'bg-purple-100 text-purple-700'},
  {label:'已完成',value:3,color:'bg-green-100 text-green-700'}
]
export function getOrderStatusInfo(v:number){return ORDER_STATUS_OPTIONS.find(o=>o.value===v)||ORDER_STATUS_OPTIONS[0]}

// Icon mapping: keyword → SVG markup (Lucide-style, stroke="currentColor" for Tailwind compatibility)
const ICON_SVGS: Record<string, string> = {
  user:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/></svg>',
  users:       '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>',
  system:      '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="3"/><path d="M12 1v2"/><path d="M12 21v2"/><path d="M4.22 4.22l1.42 1.42"/><path d="M18.36 18.36l1.42 1.42"/><path d="M1 12h2"/><path d="M21 12h2"/><path d="M4.22 19.78l1.42-1.42"/><path d="M18.36 5.64l1.42-1.42"/></svg>',
  setting:     '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 0 1 0 2.83 2 2 0 0 1-2.83 0l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-2 2 2 2 0 0 1-2-2v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 0 1-2.83 0 2 2 0 0 1 0-2.83l.06-.06A1.65 1.65 0 0 0 4.68 15a1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1-2-2 2 2 0 0 1 2-2h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 0 1 0-2.83 2 2 0 0 1 2.83 0l.06.06A1.65 1.65 0 0 0 9 4.68a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 2-2 2 2 0 0 1 2 2v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 0 1 2.83 0 2 2 0 0 1 0 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82 1.65 1.65 0 0 0 1.51 1H21a2 2 0 0 1 2 2 2 2 0 0 1-2 2h-.09a1.65 1.65 0 0 0-1.51 1z"/></svg>',
  dept:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>',
  menu:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><line x1="3" y1="12" x2="21" y2="12"/><line x1="3" y1="6" x2="21" y2="6"/><line x1="3" y1="18" x2="21" y2="18"/></svg>',
  role:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/></svg>',
  dict:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"/><path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"/><line x1="8" y1="7" x2="16" y2="7"/><line x1="8" y1="11" x2="14" y2="11"/></svg>',
  home:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"/><polyline points="9 22 9 12 15 12 15 22"/></svg>',
  log:         '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/><line x1="16" y1="13" x2="8" y2="13"/><line x1="16" y1="17" x2="8" y2="17"/><polyline points="10 9 9 9 8 9"/></svg>',
  help:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="M9.09 9a3 3 0 0 1 5.83 1c0 2-3 3-3 3"/><line x1="12" y1="17" x2="12.01" y2="17"/></svg>',
  monitor:     '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="3" width="20" height="14" rx="2" ry="2"/><line x1="8" y1="21" x2="16" y2="21"/><line x1="12" y1="17" x2="12" y2="21"/></svg>',
  key:         '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 2l-2 2m-7.61 7.61a5.5 5.5 0 1 1-7.778 7.778 5.5 5.5 0 0 1 7.777-7.777zm0 0L15.5 7.5m0 0l3 3L22 7l-3-3m-3.5 3.5L19 4"/></svg>',
  star:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"/></svg>',
  file:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>',
  tag:         '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20.59 13.41l-7.17 7.17a2 2 0 0 1-2.83 0L2 12V2h10l8.59 8.59a2 2 0 0 1 0 2.82z"/><line x1="7" y1="7" x2="7.01" y2="7"/></svg>',
  bell:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 0 1-3.46 0"/></svg>',
  chart:       '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="20" x2="18" y2="10"/><line x1="12" y1="20" x2="12" y2="4"/><line x1="6" y1="20" x2="6" y2="14"/></svg>',
  terminal:    '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polyline points="4 17 10 11 4 5"/><line x1="12" y1="19" x2="20" y2="19"/></svg>',
  shield:      '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/></svg>',
  book:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"/><path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"/><path d="M12 6v7"/><path d="M9 9l3-3 3 3"/></svg>',
  database:    '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><ellipse cx="12" cy="5" rx="9" ry="3"/><path d="M21 12c0 1.66-4 3-9 3s-9-1.34-9-3"/><path d="M3 5v14c0 1.66 4 3 9 3s9-1.34 9-3V5"/></svg>',
  folder:      '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"/></svg>',
  globe:       '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><line x1="2" y1="12" x2="22" y2="12"/><path d="M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z"/></svg>',
  mail:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z"/><polyline points="22,6 12,13 2,6"/></svg>',
  clock:       '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg>',
  image:       '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="3" width="18" height="18" rx="2" ry="2"/><circle cx="8.5" cy="8.5" r="1.5"/><polyline points="21 15 16 10 5 21"/></svg>',
  link:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M10 13a5 5 0 0 0 7.54.54l3-3a5 5 0 0 0-7.07-7.07l-1.72 1.71"/><path d="M14 11a5 5 0 0 0-7.54-.54l-3 3a5 5 0 0 0 7.07 7.07l1.71-1.71"/></svg>',
  lock:        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="11" width="18" height="11" rx="2" ry="2"/><path d="M7 11V7a5 5 0 0 1 10 0v4"/></svg>',
  api:         '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polyline points="16 18 22 12 16 6"/><polyline points="8 6 2 12 8 18"/></svg>',
}

// Icon aliases: maps alternative names to the canonical key
const ICON_ALIASES: Record<string, string> = {
  dashboard: 'home', workbench: 'home',
  settings: 'system', config: 'system',
  department: 'dept', org: 'dept', organization: 'dept', tree: 'dept', structure: 'dept',
  menus: 'menu', list: 'menu', navigation: 'menu',
  roles: 'role', permission: 'role', permissions: 'role', shield: 'shield', safe: 'shield',
  dictionary: 'dict', type: 'dict',
  logs: 'log', 'file-text': 'log', document: 'log', doc: 'file', text: 'file',
  'help-circle': 'help', question: 'help',
  desktop: 'monitor', screen: 'monitor',
  auth: 'key', login: 'key',
  favorite: 'star',
  notice: 'bell', notification: 'bell', alert: 'bell',
  'bar-chart': 'chart', stats: 'chart', analytics: 'chart',
  console: 'terminal', code: 'terminal', cli: 'terminal', command: 'terminal', terminal: 'terminal',
  data: 'database', db: 'database', table: 'database',
  folder: 'folder', directory: 'folder',
  www: 'globe', web: 'globe', internet: 'globe', site: 'globe',
  email: 'mail', inbox: 'mail', message: 'mail', contact: 'mail',
  time: 'clock', date: 'clock', calendar: 'clock', schedule: 'clock',
  img: 'image', photo: 'image', picture: 'image',
  api: 'api', rest: 'api', endpoint: 'api',
  lock: 'lock', security: 'lock', password: 'lock',
}

/** Look up an icon keyword from DB, return SVG markup. Falls back to a default icon if not found. */
export function getMenuIcon(iconName?: string): string {
  if (!iconName) return ICON_SVGS.file
  const key = iconName.toLowerCase().trim()
  // Direct match
  if (ICON_SVGS[key]) return ICON_SVGS[key].replace('<svg', '<svg pointer-events="none"')
  // Alias match
  const alias = ICON_ALIASES[key]
  if (alias && ICON_SVGS[alias]) return ICON_SVGS[alias].replace('<svg', '<svg pointer-events="none"')
  // Fallback: default icon
  return ICON_SVGS.file.replace('<svg', '<svg pointer-events="none"')
}

/** Icon selection options for the menu edit form */
const _noPtr = (s: string) => s.replace('<svg', '<svg pointer-events="none"')
export const ICON_OPTIONS: { name: string; label: string; svg: string }[] = [
  { name: '', label: '无图标', svg: _noPtr(ICON_SVGS.file) },
  { name: 'home', label: '首页', svg: _noPtr(ICON_SVGS.home) },
  { name: 'monitor', label: '监控', svg: _noPtr(ICON_SVGS.monitor) },
  { name: 'system', label: '系统', svg: _noPtr(ICON_SVGS.system) },
  { name: 'setting', label: '设置', svg: _noPtr(ICON_SVGS.setting) },
  { name: 'user', label: '用户', svg: _noPtr(ICON_SVGS.user) },
  { name: 'users', label: '用户组', svg: _noPtr(ICON_SVGS.users) },
  { name: 'role', label: '角色', svg: _noPtr(ICON_SVGS.role) },
  { name: 'shield', label: '盾牌', svg: _noPtr(ICON_SVGS.shield) },
  { name: 'dept', label: '部门', svg: _noPtr(ICON_SVGS.dept) },
  { name: 'menu', label: '菜单', svg: _noPtr(ICON_SVGS.menu) },
  { name: 'dict', label: '字典', svg: _noPtr(ICON_SVGS.dict) },
  { name: 'book', label: '书本', svg: _noPtr(ICON_SVGS.book) },
  { name: 'log', label: '日志', svg: _noPtr(ICON_SVGS.log) },
  { name: 'file', label: '文件', svg: _noPtr(ICON_SVGS.file) },
  { name: 'tag', label: '标签', svg: _noPtr(ICON_SVGS.tag) },
  { name: 'key', label: '密钥', svg: _noPtr(ICON_SVGS.key) },
  { name: 'lock', label: '锁定', svg: _noPtr(ICON_SVGS.lock) },
  { name: 'api', label: '接口', svg: _noPtr(ICON_SVGS.api) },
  { name: 'database', label: '数据库', svg: _noPtr(ICON_SVGS.database) },
  { name: 'folder', label: '文件夹', svg: _noPtr(ICON_SVGS.folder) },
  { name: 'globe', label: '地球', svg: _noPtr(ICON_SVGS.globe) },
  { name: 'mail', label: '邮件', svg: _noPtr(ICON_SVGS.mail) },
  { name: 'bell', label: '通知', svg: _noPtr(ICON_SVGS.bell) },
  { name: 'clock', label: '时间', svg: _noPtr(ICON_SVGS.clock) },
  { name: 'image', label: '图片', svg: _noPtr(ICON_SVGS.image) },
  { name: 'chart', label: '图表', svg: _noPtr(ICON_SVGS.chart) },
  { name: 'star', label: '星标', svg: _noPtr(ICON_SVGS.star) },
  { name: 'help', label: '帮助', svg: _noPtr(ICON_SVGS.help) },
  { name: 'terminal', label: '终端', svg: _noPtr(ICON_SVGS.terminal) },
  { name: 'link', label: '链接', svg: _noPtr(ICON_SVGS.link) },
] as const
