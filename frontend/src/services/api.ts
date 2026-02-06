import axios from 'axios'

const API_BASE_URL = import.meta.env.VITE_API_URL || '/api'

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

// Request interceptor for auth token
api.interceptors.request.use(config => {
  const token = localStorage.getItem('auth_token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  // API Version header for versioning
  config.headers['X-API-Version'] = '1.0'
  return config
})

// Response interceptor for error handling
api.interceptors.response.use(
  response => response,
  error => {
    console.log('API Error:', {
      status: error.response?.status,
      url: error.config?.url,
      message: error.response?.data
    })
    
    if (error.response?.status === 401) {
      console.log('401 Unauthorized - clearing auth and redirecting')
      localStorage.removeItem('auth_token')
      localStorage.removeItem('auth_user')
      window.location.href = '/login'
    }
    return Promise.reject(error.response?.data || error)
  }
)

// Auth Service
export const authService = {
  login: async (credentials: { email: string; password: string }) => {
    const { data } = await api.post('/identity/login', credentials)
    return data
  },

  register: async (userData: { email: string; password: string; firstName: string; lastName: string }) => {
    const { data } = await api.post('/identity/register', userData)
    return data
  },

  updateProfile: async (profileData: any) => {
    const { data } = await api.put('/identity/profile', profileData)
    return data
  },

  changePassword: async (passwords: { currentPassword: string; newPassword: string }) => {
    const { data } = await api.post('/identity/change-password', passwords)
    return data
  }
}

// Catalog Service
export const catalogService = {
  getProducts: async (params?: { 
    page?: number; 
    limit?: number; 
    category?: string; 
    search?: string;
    sortBy?: string;
    minPrice?: number;
    maxPrice?: number;
  }) => {
    const { data } = await api.get('/catalog/products', { params })
    return data
  },

  getProduct: async (id: string) => {
    const { data } = await api.get(`/catalog/products/${id}`)
    return data
  },

  getCategories: async () => {
    const { data } = await api.get('/catalog/categories')
    return data
  },

  getFeatured: async () => {
    const { data } = await api.get('/catalog/products/featured')
    return data
  },

  // Admin endpoints
  getAllProducts: async (params?: { page?: number; limit?: number }) => {
    const { data } = await api.get('/catalog/products/admin/all', { params })
    return data
  },

  createProduct: async (product: any) => {
    const { data } = await api.post('/catalog/products', product)
    return data
  },

  updateProduct: async (id: string, product: any) => {
    const { data } = await api.put(`/catalog/products/${id}`, product)
    return data
  },

  deleteProduct: async (id: string) => {
    await api.delete(`/catalog/products/${id}`)
  }
}

// Cart Service
export const cartService = {
  getCart: async () => {
    const { data } = await api.get('/cart')
    return data
  },

  addItem: async (productId: string, quantity: number) => {
    const { data } = await api.post('/cart/items', { productId, quantity })
    return data
  },

  updateItem: async (productId: string, quantity: number) => {
    const { data } = await api.put(`/cart/items/${productId}`, { quantity })
    return data
  },

  removeItem: async (productId: string) => {
    await api.delete(`/cart/items/${productId}`)
  },

  sync: async (items: any[]) => {
    const { data } = await api.post('/cart/sync', { items })
    return data
  },

  clear: async () => {
    await api.delete('/cart')
  }
}

// Transaction Service
export const transactionService = {
  createOrder: async (orderData: {
    shippingAddress: any;
    paymentMethod: string;
    cardDetails?: any;
  }) => {
    const { data } = await api.post('/transactions/orders', orderData)
    return data
  },

  getOrders: async () => {
    const { data } = await api.get('/transactions/orders')
    return data
  },

  getOrder: async (id: string) => {
    const { data } = await api.get(`/transactions/orders/${id}`)
    return data
  },

  cancelOrder: async (id: string) => {
    const { data } = await api.post(`/transactions/orders/${id}/cancel`)
    return data
  },

  // Admin
  getAllOrders: async (params?: { status?: string; page?: number }) => {
    const { data } = await api.get('/transactions/orders/admin/all', { params })
    return data
  },

  updateOrderStatus: async (id: string, status: string) => {
    const { data } = await api.put(`/transactions/orders/${id}/status`, { status })
    return data
  }
}

// Admin Service
export const adminService = {
  getDashboard: async () => {
    const { data } = await api.get('/admin/dashboard')
    return data
  },

  getUsers: async (params?: { page?: number; role?: string }) => {
    const { data } = await api.get('/admin/users', { params })
    return data
  },

  updateUserRole: async (userId: string, role: string) => {
    const { data } = await api.put(`/admin/users/${userId}/role`, { role })
    return data
  },

  getAnalytics: async (period?: string) => {
    const { data } = await api.get('/admin/analytics', { params: { period } })
    return data
  }
}

export default api
