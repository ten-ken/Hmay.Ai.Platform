import { useAuthStore } from '../stores/auth'

/** Check if the current user has a specific permission. Returns true if no permission required. */
export function hasPermission(perm?: string): boolean {
  if (!perm || perm === '') return true
  const store = useAuthStore()
  // Guard: store not yet initialized
  if (!store) return true
  // User not logged in
  if (!store.token) return false
  // Permissions not yet loaded (page refresh, still fetching) -> temporarily allow
  if (!store.user) return true
  // Guard: ensure permissions is a valid array
  if (!Array.isArray(store.permissions)) return false
  // Admin wildcard: has * means full access
  if (store.permissions.includes('*') || store.permissions.includes('admin')) return true
  // No permissions configured -> admin/full access
  if (store.permissions.length === 0) return true
  return store.permissions.includes(perm)
}

/** Vue directive: v-permission="'system:user:create'" */
export const vPermission = {
  mounted(el: HTMLElement, binding: { value?: string }) {
    checkPerm(el, binding.value)
  },
  updated(el: HTMLElement, binding: { value?: string }) {
    checkPerm(el, binding.value)
  },
}

function checkPerm(el: HTMLElement, perm?: string) {
  if (!hasPermission(perm)) {
    el.style.display = 'none'
  } else {
    el.style.display = ''
  }
}
