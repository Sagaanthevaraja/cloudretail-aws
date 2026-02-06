import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { authService } from '@/services/api'

export interface User {
  id: string
  email: string
  firstName: string
  lastName: string
  role: 'Customer' | 'Admin'
  avatar?: string
}

// Helper function to decode JWT and extract claims
function decodeJWT(token: string): any {
  try {
    const base64Url = token.split('.')[1]
    const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/')
    const jsonPayload = decodeURIComponent(atob(base64).split('').map(c => {
      return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2)
    }).join(''))
    return JSON.parse(jsonPayload)
  } catch (error) {
    console.error('Failed to decode JWT:', error)
    return null
  }
}

export const useAuthStore = defineStore('auth', () => {
  const user = ref<User | null>(null)
  const token = ref<string | null>(null)
  const loading = ref(false)

  const isAuthenticated = computed(() => !!token.value && !!user.value)
  const isAdmin = computed(() => user.value?.role === 'Admin')
  const fullName = computed(() => 
    user.value ? `${user.value.firstName} ${user.value.lastName}` : ''
  )

  function initializeAuth() {
    const storedToken = localStorage.getItem('auth_token')
    const storedUser = localStorage.getItem('auth_user')
    
    console.log('Initializing Auth:', {
      hasToken: !!storedToken,
      hasUser: !!storedUser,
      storedUser: storedUser ? JSON.parse(storedUser) : null
    })
    
    if (storedToken && storedUser) {
      token.value = storedToken
      user.value = JSON.parse(storedUser)
      console.log('Auth initialized with user:', user.value)
    } else {
      console.log('No stored auth data found')
    }
  }

  async function login(email: string, password: string) {
    loading.value = true
    try {
      const response = await authService.login({ email, password })
      token.value = response.token
      
      // Decode JWT to extract user info and role
      const claims = decodeJWT(response.token)
      console.log('JWT Claims:', claims)
      
      user.value = {
        id: claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] || claims.sub || '',
        email: claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] || claims.email || email,
        firstName: claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname'] || claims.given_name || '',
        lastName: claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname'] || claims.family_name || '',
        role: claims['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || claims.role || 'Customer'
      }
      
      console.log('Decoded User:', user.value)
      console.log('User Role:', user.value.role)
      console.log('Is Admin?', user.value.role === 'Admin')
      
      localStorage.setItem('auth_token', response.token)
      localStorage.setItem('auth_user', JSON.stringify(user.value))
      
      return { success: true }
    } catch (error: any) {
      console.error('Login error:', error)
      return { success: false, error: error.message || 'Login failed' }
    } finally {
      loading.value = false
    }
  }

  async function register(data: { email: string; password: string; firstName: string; lastName: string }) {
    loading.value = true
    try {
      const response = await authService.register(data)
      token.value = response.token
      
      // Decode JWT to extract user info and role
      const claims = decodeJWT(response.token)
      user.value = {
        id: claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] || claims.sub || '',
        email: claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] || claims.email || data.email,
        firstName: claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname'] || claims.given_name || data.firstName,
        lastName: claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname'] || claims.family_name || data.lastName,
        role: claims['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || claims.role || 'Customer'
      }
      
      localStorage.setItem('auth_token', response.token)
      localStorage.setItem('auth_user', JSON.stringify(user.value))
      
      return { success: true }
    } catch (error: any) {
      return { success: false, error: error.message || 'Registration failed' }
    } finally {
      loading.value = false
    }
  }

  function logout() {
    user.value = null
    token.value = null
    localStorage.removeItem('auth_token')
    localStorage.removeItem('auth_user')
  }

  async function updateProfile(data: Partial<User>) {
    if (!user.value) return { success: false, error: 'Not authenticated' }
    
    loading.value = true
    try {
      const response = await authService.updateProfile(data)
      user.value = { ...user.value, ...response }
      localStorage.setItem('auth_user', JSON.stringify(user.value))
      return { success: true }
    } catch (error: any) {
      return { success: false, error: error.message || 'Update failed' }
    } finally {
      loading.value = false
    }
  }

  return {
    user,
    token,
    loading,
    isAuthenticated,
    isAdmin,
    fullName,
    initializeAuth,
    login,
    register,
    logout,
    updateProfile
  }
})
