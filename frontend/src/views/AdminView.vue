<template>
  <div class="admin">
    <div class="admin__sidebar">
      <div class="sidebar-header">
        <span class="logo-icon">◈</span>
        <span class="logo-text">Admin Panel</span>
      </div>

      <nav class="sidebar-nav">
        <button 
          v-for="item in navItems" 
          :key="item.id"
          class="nav-item"
          :class="{ active: activeSection === item.id }"
          @click="activeSection = item.id"
        >
          <span class="material-icons-outlined">{{ item.icon }}</span>
          <span class="nav-label">{{ item.label }}</span>
        </button>
      </nav>

      <div class="sidebar-footer">
        <RouterLink to="/" class="back-link">
          <span class="material-icons-outlined">arrow_back</span>
          Back to Store
        </RouterLink>
      </div>
    </div>

    <main class="admin__content">
      <header class="admin__header">
        <h1>{{ currentSection?.label || 'Dashboard' }}</h1>
        <div class="header-actions">
          <div class="admin-user">
            <div class="avatar">{{ adminInitials }}</div>
            <span>{{ adminName }}</span>
          </div>
        </div>
      </header>

      <!-- Dashboard -->
      <div v-if="activeSection === 'dashboard'" class="dashboard">
        <div class="stats-grid">
          <div class="stat-card">
            <div class="stat-icon revenue">
              <span class="material-icons-outlined">attach_money</span>
            </div>
            <div class="stat-info">
              <span class="stat-value">${{ formatNumber(dashboardStats.revenue) }}</span>
              <span class="stat-label">Total Revenue</span>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-icon orders">
              <span class="material-icons-outlined">shopping_bag</span>
            </div>
            <div class="stat-info">
              <span class="stat-value">{{ dashboardStats.orders }}</span>
              <span class="stat-label">Total Orders</span>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-icon products">
              <span class="material-icons-outlined">inventory_2</span>
            </div>
            <div class="stat-info">
              <span class="stat-value">{{ dashboardStats.products }}</span>
              <span class="stat-label">Active Products</span>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-icon customers">
              <span class="material-icons-outlined">people</span>
            </div>
            <div class="stat-info">
              <span class="stat-value">{{ dashboardStats.customers }}</span>
              <span class="stat-label">Total Customers</span>
            </div>
          </div>
        </div>

        <div class="dashboard-grid">
          <div class="recent-orders-card">
            <h3>Recent Orders</h3>
            <div class="orders-list">
              <div v-for="order in recentOrders" :key="order.id" class="order-item">
                <div class="order-info">
                  <span class="order-id">#{{ order.id?.substring(0, 8) || 'N/A' }}</span>
                  <span class="order-customer">{{ order.customerEmail || 'Guest' }}</span>
                </div>
                <div class="order-details">
                  <span class="order-amount">${{ (order.totalAmount || 0).toFixed(2) }}</span>
                  <span class="status-badge" :class="(order.status || 'pending').toLowerCase()">
                    {{ order.status || 'Pending' }}
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Products Section -->
      <div v-if="activeSection === 'products'" class="products-section">
        <div class="section-header">
          <div class="search-box">
            <span class="material-icons-outlined">search</span>
            <input 
              type="text" 
              placeholder="Search products..." 
              v-model="productSearch"
              @input="loadProducts"
            >
          </div>
          <button class="btn btn--primary" @click="openProductModal()">
            <span class="material-icons-outlined">add</span>
            Add Product
          </button>
        </div>

        <div v-if="productsLoading" class="loading">Loading products...</div>
        
        <div v-else class="data-table">
          <table>
            <thead>
              <tr>
                <th>Product</th>
                <th>Category</th>
                <th>Price</th>
                <th>Stock</th>
                <th>Status</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="product in products" :key="product.id">
                <td class="product-cell">
                  <img :src="product.imageUrl" :alt="product.name">
                  <span>{{ product.name }}</span>
                </td>
                <td>{{ product.category }}</td>
                <td>${{ (product.price || 0).toFixed(2) }}</td>
                <td>
                  <span :class="{ 'low-stock': product.stock < 10 }">
                    {{ product.stock }}
                  </span>
                </td>
                <td>
                  <span class="status-badge" :class="product.isActive ? 'active' : 'inactive'">
                    {{ product.isActive ? 'Active' : 'Inactive' }}
                  </span>
                </td>
                <td class="actions-cell">
                  <button class="action-btn edit" @click="openProductModal(product)" title="Edit">
                    <span class="material-icons-outlined">edit</span>
                  </button>
                  <button class="action-btn delete" @click="deleteProduct(product.id)" title="Delete">
                    <span class="material-icons-outlined">delete</span>
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
          
          <div v-if="products.length === 0" class="empty-state">
            <span class="material-icons-outlined">inventory_2</span>
            <p>No products found</p>
          </div>
        </div>
      </div>

      <!-- Orders Section -->
      <div v-if="activeSection === 'orders'" class="orders-section">
        <div class="section-header">
          <div class="search-box">
            <span class="material-icons-outlined">search</span>
            <input 
              type="text" 
              placeholder="Search orders..." 
              v-model="orderSearch"
              @input="loadOrders"
            >
          </div>
          <div class="filter-group">
            <select v-model="orderStatusFilter" @change="loadOrders">
              <option value="">All Status</option>
              <option value="Pending">Pending</option>
              <option value="Processing">Processing</option>
              <option value="Shipped">Shipped</option>
              <option value="Delivered">Delivered</option>
              <option value="Cancelled">Cancelled</option>
            </select>
          </div>
        </div>

        <div v-if="ordersLoading" class="loading">Loading orders...</div>

        <div v-else class="data-table">
          <table>
            <thead>
              <tr>
                <th>Order ID</th>
                <th>Customer</th>
                <th>Date</th>
                <th>Items</th>
                <th>Total</th>
                <th>Status</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="order in orders" :key="order.id">
                <td class="order-id">#{{ order.id.substring(0, 8) }}</td>
                <td>{{ order.customerEmail }}</td>
                <td>{{ formatDate(order.createdAt) }}</td>
                <td>{{ order.items?.length || 0 }} items</td>
                <td>${{ (order.totalAmount || 0).toFixed(2) }}</td>
                <td>
                  <select 
                    class="status-select"
                    :class="order.status.toLowerCase()"
                    v-model="order.status"
                    @change="updateOrderStatus(order.id, order.status)"
                  >
                    <option value="Pending">Pending</option>
                    <option value="Confirmed">Confirmed</option>
                    <option value="Processing">Processing</option>
                    <option value="Shipped">Shipped</option>
                    <option value="Delivered">Delivered</option>
                    <option value="Cancelled">Cancelled</option>
                  </select>
                </td>
                <td class="actions-cell">
                  <button class="action-btn view" @click="viewOrderDetails(order)" title="View Details">
                    <span class="material-icons-outlined">visibility</span>
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
          
          <div v-if="orders.length === 0" class="empty-state">
            <span class="material-icons-outlined">shopping_bag</span>
            <p>No orders found</p>
          </div>
        </div>
      </div>
    </main>

    <!-- Product Modal -->
    <div v-if="showProductModal" class="modal-overlay" @click.self="closeProductModal">
      <div class="modal">
        <div class="modal-header">
          <h2>{{ editingProduct ? 'Edit Product' : 'Add New Product' }}</h2>
          <button class="close-btn" @click="closeProductModal">
            <span class="material-icons-outlined">close</span>
          </button>
        </div>
        <form @submit.prevent="saveProduct" class="modal-body">
          <div class="form-row">
            <div class="input-group">
              <label>Product Name*</label>
              <input 
                type="text" 
                v-model="productForm.name" 
                required
                placeholder="Enter product name"
              >
            </div>
          </div>

          <div class="form-row">
            <div class="input-group">
              <label>Category*</label>
              <input 
                type="text" 
                v-model="productForm.category" 
                required
                placeholder="e.g., Electronics"
              >
            </div>
            <div class="input-group">
              <label>Brand</label>
              <input 
                type="text" 
                v-model="productForm.brand" 
                placeholder="Enter brand name"
              >
            </div>
          </div>

          <div class="input-group">
            <label>Description*</label>
            <textarea 
              v-model="productForm.description" 
              rows="4" 
              required
              placeholder="Enter product description"
            ></textarea>
          </div>

          <div class="form-row">
            <div class="input-group">
              <label>Price*</label>
              <input 
                type="number" 
                v-model.number="productForm.price" 
                step="0.01" 
                min="0"
                required
                placeholder="0.00"
              >
            </div>
            <div class="input-group">
              <label>Stock Quantity*</label>
              <input 
                type="number" 
                v-model.number="productForm.stock" 
                min="0"
                required
                placeholder="0"
              >
            </div>
          </div>

          <div class="input-group">
            <label>Image URL*</label>
            <input 
              type="url" 
              v-model="productForm.imageUrl" 
              required
              placeholder="https://example.com/image.jpg"
            >
          </div>

          <div class="input-group checkbox-group">
            <label>
              <input type="checkbox" v-model="productForm.isActive">
              <span>Active (visible to customers)</span>
            </label>
          </div>

          <div class="modal-footer">
            <button type="button" class="btn btn--secondary" @click="closeProductModal">
              Cancel
            </button>
            <button type="submit" class="btn btn--primary" :disabled="productSaving">
              {{ productSaving ? 'Saving...' : 'Save Product' }}
            </button>
          </div>
        </form>
      </div>
    </div>

    <!-- Order Details Modal -->
    <div v-if="showOrderModal" class="modal-overlay" @click.self="closeOrderModal">
      <div class="modal modal-large">
        <div class="modal-header">
          <h2>Order Details - #{{ selectedOrder?.id.substring(0, 8) }}</h2>
          <button class="close-btn" @click="closeOrderModal">
            <span class="material-icons-outlined">close</span>
          </button>
        </div>
        <div class="modal-body" v-if="selectedOrder">
          <div class="order-details-grid">
            <div class="detail-section">
              <h3>Customer Information</h3>
              <p><strong>Email:</strong> {{ selectedOrder.customerEmail }}</p>
              <p><strong>Name:</strong> {{ selectedOrder.shippingAddress?.fullName }}</p>
              <p><strong>Phone:</strong> {{ selectedOrder.shippingAddress?.phone }}</p>
            </div>

            <div class="detail-section">
              <h3>Shipping Address</h3>
              <p>{{ selectedOrder.shippingAddress?.street }}</p>
              <p>{{ selectedOrder.shippingAddress?.city }}, {{ selectedOrder.shippingAddress?.state }} {{ selectedOrder.shippingAddress?.zipCode }}</p>
              <p>{{ selectedOrder.shippingAddress?.country }}</p>
            </div>

            <div class="detail-section">
              <h3>Order Status</h3>
              <select 
                class="status-select large"
                :class="selectedOrder.status.toLowerCase()"
                v-model="selectedOrder.status"
                @change="updateOrderStatus(selectedOrder.id, selectedOrder.status, true)"
              >
                <option value="Pending">Pending</option>
                <option value="Processing">Processing</option>
                <option value="Shipped">Shipped</option>
                <option value="Delivered">Delivered</option>
                <option value="Cancelled">Cancelled</option>
              </select>
              <p class="text-muted">Created: {{ formatDate(selectedOrder.createdAt) }}</p>
            </div>

            <div class="detail-section">
              <h3>Payment Method</h3>
              <p>{{ selectedOrder.paymentMethod }}</p>
              <p><strong>Total Amount:</strong> ${{ (selectedOrder?.totalAmount || 0).toFixed(2) }}</p>
            </div>
          </div>

          <div class="detail-section full-width">
            <h3>Order Items</h3>
            <table class="items-table">
              <thead>
                <tr>
                  <th>Product</th>
                  <th>Quantity</th>
                  <th>Price</th>
                  <th>Total</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="item in selectedOrder.items" :key="item.productId">
                  <td>{{ item.productName }}</td>
                  <td>{{ item.quantity }}</td>
                  <td>${{ (item.price || 0).toFixed(2) }}</td>
                  <td>${{ ((item.quantity || 0) * (item.price || 0)).toFixed(2) }}</td>
                </tr>
              </tbody>
              <tfoot>
                <tr>
                  <td colspan="3"><strong>Total</strong></td>
                  <td><strong>${{ (selectedOrder?.totalAmount || 0).toFixed(2) }}</strong></td>
                </tr>
              </tfoot>
            </table>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { catalogService, transactionService } from '@/services/api'
import { useToastStore } from '@/stores/toast'

const toast = useToastStore()

const activeSection = ref('dashboard')
const productSearch = ref('')
const orderSearch = ref('')
const orderStatusFilter = ref('')

// Loading states
const productsLoading = ref(false)
const ordersLoading = ref(false)
const productSaving = ref(false)

// Data
const products = ref<any[]>([])
const orders = ref<any[]>([])
const recentOrders = ref<any[]>([])
const dashboardStats = ref({
  revenue: 0,
  orders: 0,
  products: 0,
  customers: 0
})

// Modals
const showProductModal = ref(false)
const showOrderModal = ref(false)
const editingProduct = ref<any>(null)
const selectedOrder = ref<any>(null)

// Product form
const productForm = ref({
  name: '',
  description: '',
  price: 0,
  category: '',
  brand: '',
  imageUrl: '',
  stock: 0,
  isActive: true
})

const navItems = [
  { id: 'dashboard', label: 'Dashboard', icon: 'dashboard' },
  { id: 'products', label: 'Products', icon: 'inventory_2' },
  { id: 'orders', label: 'Orders', icon: 'shopping_bag' }
]

const currentSection = computed(() => navItems.find(i => i.id === activeSection.value))

const adminName = computed(() => {
  const user = JSON.parse(localStorage.getItem('auth_user') || '{}')
  return `${user.firstName || 'Admin'} ${user.lastName || 'User'}`
})

const adminInitials = computed(() => {
  const user = JSON.parse(localStorage.getItem('auth_user') || '{}')
  const first = user.firstName?.charAt(0) || 'A'
  const last = user.lastName?.charAt(0) || 'U'
  return `${first}${last}`
})

// Format functions
const formatNumber = (num: number) => {
  return num.toLocaleString()
}

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  })
}

// Load dashboard data
const loadDashboard = async () => {
  try {
    const ordersResponse = await transactionService.getAllOrders()
    const ordersData = Array.isArray(ordersResponse) ? ordersResponse : (ordersResponse.orders || [])
    const productsData = await catalogService.getProducts({ limit: 1000 })
    
    // Calculate stats
    dashboardStats.value = {
      revenue: ordersData.reduce((sum: number, order: any) => sum + (order.totalAmount || order.total || 0), 0),
      orders: ordersData.length,
      products: productsData.products?.length || 0,
      customers: new Set(ordersData.map((o: any) => o.customerEmail || o.userId)).size
    }
    
    // Get recent orders
    recentOrders.value = ordersData.slice(0, 5).map((order: any) => ({
      ...order,
      id: order.id,
      orderNumber: order.orderNumber || `ORD-${order.id?.substring(0, 8)}`,
      customerEmail: order.customerEmail || order.userId || 'Unknown',
      date: order.createdAt || order.date,
      totalAmount: order.total || order.totalAmount || 0,
      status: order.status || 'Pending'
    }))
  } catch (error: any) {
    console.error('Failed to load dashboard:', error)
    toast.error('Failed to load dashboard data')
  }
}

// Products CRUD
const loadProducts = async () => {
  productsLoading.value = true
  try {
    const response = await catalogService.getAllProducts({ 
      limit: 100
    })
    let allProducts = response.products || []
    
    // Apply search filter on frontend
    if (productSearch.value) {
      const searchLower = productSearch.value.toLowerCase()
      allProducts = allProducts.filter((p: any) => 
        p.name?.toLowerCase().includes(searchLower) ||
        p.category?.toLowerCase().includes(searchLower) ||
        p.brand?.toLowerCase().includes(searchLower)
      )
    }
    
    products.value = allProducts
  } catch (error: any) {
    console.error('Failed to load products:', error)
    toast.error('Failed to load products')
  } finally {
    productsLoading.value = false
  }
}

const openProductModal = (product?: any) => {
  if (product) {
    editingProduct.value = product
    productForm.value = { ...product }
  } else {
    editingProduct.value = null
    productForm.value = {
      name: '',
      description: '',
      price: 0,
      category: '',
      brand: '',
      imageUrl: '',
      stock: 0,
      isActive: true
    }
  }
  showProductModal.value = true
}

const closeProductModal = () => {
  showProductModal.value = false
  editingProduct.value = null
}

const saveProduct = async () => {
  productSaving.value = true
  try {
    if (editingProduct.value) {
      await catalogService.updateProduct(editingProduct.value.id, productForm.value)
      toast.success('Product updated successfully')
    } else {
      await catalogService.createProduct(productForm.value)
      toast.success('Product created successfully')
    }
    closeProductModal()
    await loadProducts()
  } catch (error: any) {
    console.error('Failed to save product:', error)
    toast.error('Failed to save product')
  } finally {
    productSaving.value = false
  }
}

const deleteProduct = async (id: string) => {
  if (!confirm('Are you sure you want to delete this product?')) return
  
  try {
    await catalogService.deleteProduct(id)
    toast.success('Product deleted successfully')
    await loadProducts()
  } catch (error: any) {
    console.error('Failed to delete product:', error)
    toast.error('Failed to delete product')
  }
}

// Orders management
const loadOrders = async () => {
  ordersLoading.value = true
  try {
    const response = await transactionService.getAllOrders()
    // Handle both array response and object with array
    const allOrders = Array.isArray(response) ? response : (response.orders || [])
    orders.value = allOrders.filter((order: any) => {
      const matchesSearch = !orderSearch.value || 
        (order.id && order.id.toLowerCase().includes(orderSearch.value.toLowerCase())) ||
        (order.orderNumber && order.orderNumber.toLowerCase().includes(orderSearch.value.toLowerCase())) ||
        (order.customerEmail && order.customerEmail.toLowerCase().includes(orderSearch.value.toLowerCase()))
      
      const matchesStatus = !orderStatusFilter.value || order.status === orderStatusFilter.value
      
      return matchesSearch && matchesStatus
    }).map((order: any) => ({
      ...order,
      id: order.id,
      orderNumber: order.orderNumber || `ORD-${order.id?.substring(0, 8)}`,
      customerEmail: order.customerEmail || order.userId || 'Unknown',
      createdAt: order.createdAt || order.date,
      totalAmount: order.total || order.totalAmount || 0,
      status: order.status || 'Pending',
      items: order.items || []
    }))
  } catch (error: any) {
    console.error('Failed to load orders:', error)
    toast.error('Failed to load orders')
    orders.value = []
  } finally {
    ordersLoading.value = false
  }
}

const updateOrderStatus = async (orderId: string, status: string, reload = false) => {
  try {
    await transactionService.updateOrderStatus(orderId, status)
    toast.success('Order status updated successfully')
    if (reload) {
      await loadOrders()
    }
  } catch (error: any) {
    console.error('Failed to update order status:', error)
    toast.error('Failed to update order status')
    // Reload to revert the change
    await loadOrders()
  }
}

const viewOrderDetails = (order: any) => {
  selectedOrder.value = order
  showOrderModal.value = true
}

const closeOrderModal = () => {
  showOrderModal.value = false
  selectedOrder.value = null
}

// Initial load
onMounted(async () => {
  await loadDashboard()
})

// Watch active section
watch(activeSection, (newSection: string) => {
  if (newSection === 'products') {
    loadProducts()
  } else if (newSection === 'orders') {
    loadOrders()
  } else if (newSection === 'dashboard') {
    loadDashboard()
  }
})
</script>

<style lang="scss">
.admin {
  display: grid;
  grid-template-columns: 260px 1fr;
  min-height: 100vh;
  background: #f5f7fa;
}

.admin__sidebar {
  background: white;
  border-right: 1px solid #e1e8ed;
  display: flex;
  flex-direction: column;
  position: sticky;
  top: 0;
  height: 100vh;
}

.sidebar-header {
  padding: 2rem 1.5rem;
  display: flex;
  align-items: center;
  gap: 0.75rem;
  border-bottom: 1px solid #e1e8ed;

  .logo-icon {
    font-size: 2rem;
    color: #a855f7;
  }

  .logo-text {
    font-weight: 600;
    font-size: 1.25rem;
  }
}

.sidebar-nav {
  flex: 1;
  padding: 1rem 0;
}

.nav-item {
  width: 100%;
  padding: 1rem 1.5rem;
  display: flex;
  align-items: center;
  gap: 0.75rem;
  border: none;
  background: none;
  cursor: pointer;
  transition: all 0.2s;
  color: #64748b;
  font-size: 0.95rem;

  &:hover {
    background: #f8fafc;
    color: #a855f7;
  }

  &.active {
    background: linear-gradient(135deg, #a855f7 0%, #6b21a8 100%);
    color: white;
    border-left: 4px solid #14b8a6;
  }

  .material-icons-outlined {
    font-size: 1.5rem;
  }
}

.sidebar-footer {
  padding: 1.5rem;
  border-top: 1px solid #e1e8ed;
}

.back-link {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  color: #64748b;
  text-decoration: none;
  font-size: 0.95rem;
  transition: color 0.2s;

  &:hover {
    color: #a855f7;
  }
}

.admin__content {
  padding: 2rem;
  overflow-y: auto;
}

.admin__header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 2rem;

  h1 {
    font-size: 2rem;
    font-weight: 700;
    color: #1e293b;
  }
}

.header-actions {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.admin-user {
  display: flex;
  align-items: center;
  gap: 0.75rem;

  .avatar {
    width: 40px;
    height: 40px;
    border-radius: 50%;
    background: linear-gradient(135deg, #a855f7 0%, #6b21a8 100%);
    display: flex;
    align-items: center;
    justify-content: center;
    color: white;
    font-weight: 600;
  }
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 1.5rem;
  margin-bottom: 2rem;
}

.stat-card {
  background: white;
  padding: 1.5rem;
  border-radius: 12px;
  display: flex;
  align-items: center;
  gap: 1rem;
  box-shadow: 0 2px 8px rgba(0,0,0,0.05);

  .stat-icon {
    width: 60px;
    height: 60px;
    border-radius: 12px;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 1.75rem;

    &.revenue { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; }
    &.orders { background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%); color: white; }
    &.products { background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%); color: white; }
    &.customers { background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%); color: white; }
  }

  .stat-info {
    flex: 1;
    display: flex;
    flex-direction: column;
    gap: 0.25rem;
  }

  .stat-value {
    font-size: 1.75rem;
    font-weight: 700;
    color: #1e293b;
  }

  .stat-label {
    font-size: 0.875rem;
    color: #64748b;
  }
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  margin-bottom: 1.5rem;
}

.search-box {
  flex: 1;
  max-width: 400px;
  position: relative;

  .material-icons-outlined {
    position: absolute;
    left: 1rem;
    top: 50%;
    transform: translateY(-50%);
    color: #94a3b8;
  }

  input {
    width: 100%;
    padding: 0.75rem 1rem 0.75rem 3rem;
    border: 1px solid #e2e8f0;
    border-radius: 8px;
    font-size: 0.95rem;

    &:focus {
      outline: none;
      border-color: #a855f7;
    }
  }
}

.filter-group {
  select {
    padding: 0.75rem 1rem;
    border: 1px solid #e2e8f0;
    border-radius: 8px;
    font-size: 0.95rem;
    background: white;
    cursor: pointer;

    &:focus {
      outline: none;
      border-color: #a855f7;
    }
  }
}

.data-table {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 2px 8px rgba(0,0,0,0.05);

  table {
    width: 100%;
    border-collapse: collapse;

    thead {
      background: #f8fafc;

      th {
        padding: 1rem;
        text-align: left;
        font-weight: 600;
        color: #475569;
        font-size: 0.875rem;
        text-transform: uppercase;
        letter-spacing: 0.05em;
      }
    }

    tbody {
      tr {
        border-bottom: 1px solid #e2e8f0;
        transition: background 0.2s;

        &:hover {
          background: #f8fafc;
        }

        &:last-child {
          border-bottom: none;
        }
      }

      td {
        padding: 1rem;
        color: #334155;
      }
    }
  }
}

.product-cell {
  display: flex;
  align-items: center;
  gap: 1rem;

  img {
    width: 50px;
    height: 50px;
    object-fit: cover;
    border-radius: 8px;
  }
}

.order-id {
  font-family: 'Courier New', monospace;
  font-weight: 600;
  color: #a855f7;
}

.actions-cell {
  display: flex;
  gap: 0.5rem;
}

.action-btn {
  padding: 0.5rem;
  border: none;
  background: none;
  cursor: pointer;
  border-radius: 6px;
  transition: all 0.2s;
  color: #64748b;

  &:hover {
    background: #f1f5f9;
    color: #a855f7;
  }

  &.delete:hover {
    background: #fee2e2;
    color: #dc2626;
  }
}

.status-badge {
  display: inline-block;
  padding: 0.375rem 0.75rem;
  border-radius: 20px;
  font-size: 0.875rem;
  font-weight: 500;

  &.active { background: #d1fae5; color: #065f46; }
  &.inactive { background: #fee2e2; color: #991b1b; }
  &.pending { background: #fef3c7; color: #92400e; }
  &.processing { background: #dbeafe; color: #1e40af; }
  &.shipped { background: #e0e7ff; color: #3730a3; }
  &.delivered { background: #d1fae5; color: #065f46; }
  &.cancelled { background: #fee2e2; color: #991b1b; }
}

.status-select {
  padding: 0.5rem;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  font-size: 0.875rem;
  font-weight: 500;
  cursor: pointer;

  &.pending { background: #fef3c7; color: #92400e; }
  &.processing { background: #dbeafe; color: #1e40af; }
  &.shipped { background: #e0e7ff; color: #3730a3; }
  &.delivered { background: #d1fae5; color: #065f46; }
  &.cancelled { background: #fee2e2; color: #991b1b; }

  &.large {
    padding: 0.75rem 1rem;
    font-size: 1rem;
    width: 100%;
  }
}

.low-stock {
  color: #dc2626;
  font-weight: 600;
}

.empty-state {
  padding: 4rem 2rem;
  text-align: center;
  color: #94a3b8;

  .material-icons-outlined {
    font-size: 4rem;
    margin-bottom: 1rem;
  }

  p {
    font-size: 1.125rem;
  }
}

.loading {
  padding: 4rem 2rem;
  text-align: center;
  color: #64748b;
  font-size: 1.125rem;
}

// Modal styles
.modal-overlay {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
  padding: 2rem;
}

.modal {
  background: white;
  border-radius: 12px;
  width: 100%;
  max-width: 600px;
  max-height: 90vh;
  overflow: hidden;
  display: flex;
  flex-direction: column;

  &.modal-large {
    max-width: 900px;
  }
}

.modal-header {
  padding: 1.5rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: center;

  h2 {
    font-size: 1.5rem;
    font-weight: 600;
    color: #1e293b;
  }
}

.close-btn {
  padding: 0.5rem;
  border: none;
  background: none;
  cursor: pointer;
  color: #64748b;
  transition: color 0.2s;

  &:hover {
    color: #1e293b;
  }
}

.modal-body {
  padding: 1.5rem;
  overflow-y: auto;
}

.form-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1rem;
  margin-bottom: 1rem;
}

.input-group {
  margin-bottom: 1rem;

  label {
    display: block;
    margin-bottom: 0.5rem;
    font-weight: 500;
    color: #334155;
    font-size: 0.95rem;
  }

  input, textarea, select {
    width: 100%;
    padding: 0.75rem;
    border: 1px solid #e2e8f0;
    border-radius: 8px;
    font-size: 0.95rem;

    &:focus {
      outline: none;
      border-color: #a855f7;
    }
  }

  textarea {
    resize: vertical;
    font-family: inherit;
  }

  &.checkbox-group {
    label {
      display: flex;
      align-items: center;
      cursor: pointer;

      input[type="checkbox"] {
        width: auto;
        margin-right: 0.5rem;
      }
    }
  }
}

.modal-footer {
  display: flex;
  justify-content: flex-end;
  gap: 1rem;
  padding-top: 1rem;
  border-top: 1px solid #e2e8f0;
}

.btn {
  padding: 0.75rem 1.5rem;
  border: none;
  border-radius: 8px;
  font-size: 0.95rem;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
  display: inline-flex;
  align-items: center;
  gap: 0.5rem;

  &:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }

  &--primary {
    background: linear-gradient(135deg, #a855f7 0%, #6b21a8 100%);
    color: white;

    &:hover:not(:disabled) {
      transform: translateY(-2px);
      box-shadow: 0 4px 12px rgba(168, 85, 247, 0.3);
    }
  }

  &--secondary {
    background: #f1f5f9;
    color: #475569;

    &:hover:not(:disabled) {
      background: #e2e8f0;
    }
  }
}

.dashboard-grid {
  display: grid;
  gap: 1.5rem;
}

.recent-orders-card {
  background: white;
  padding: 1.5rem;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.05);

  h3 {
    margin-bottom: 1rem;
    color: #1e293b;
    font-size: 1.25rem;
  }
}

.orders-list {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.order-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem;
  background: #f8fafc;
  border-radius: 8px;
  transition: background 0.2s;

  &:hover {
    background: #f1f5f9;
  }
}

.order-info {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;

  .order-id {
    font-weight: 600;
    font-family: 'Courier New', monospace;
    color: #a855f7;
  }

  .order-customer {
    font-size: 0.875rem;
    color: #64748b;
  }
}

.order-details {
  display: flex;
  align-items: center;
  gap: 1rem;

  .order-amount {
    font-weight: 600;
    color: #1e293b;
  }
}

.order-details-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1.5rem;
  margin-bottom: 1.5rem;
}

.detail-section {
  h3 {
    font-size: 1rem;
    font-weight: 600;
    color: #1e293b;
    margin-bottom: 0.75rem;
  }

  p {
    color: #64748b;
    margin-bottom: 0.5rem;
    font-size: 0.95rem;
  }

  &.full-width {
    grid-column: 1 / -1;
  }
}

.text-muted {
  color: #94a3b8;
  font-size: 0.875rem;
}

.items-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 1rem;

  thead {
    background: #f8fafc;
  }

  th, td {
    padding: 0.75rem;
    text-align: left;
    border-bottom: 1px solid #e2e8f0;
  }

  tfoot {
    font-weight: 600;

    td {
      border-top: 2px solid #e2e8f0;
      border-bottom: none;
    }
  }
}
</style>
