import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { cartService } from '@/services/api'

export interface CartItem {
  productId: string
  name: string
  price: number
  quantity: number
  image: string
  maxStock: number
}

export const useCartStore = defineStore('cart', () => {
  const items = ref<CartItem[]>([])
  const loading = ref(false)

  const totalItems = computed(() => 
    items.value.reduce((sum, item) => sum + item.quantity, 0)
  )

  const subtotal = computed(() => 
    items.value.reduce((sum, item) => sum + (item.price * item.quantity), 0)
  )

  const tax = computed(() => subtotal.value * 0.08)
  const shipping = computed(() => subtotal.value > 100 ? 0 : 9.99)
  const total = computed(() => subtotal.value + tax.value + shipping.value)

  function initializeCart() {
    const stored = localStorage.getItem('cart_items')
    if (stored) {
      items.value = JSON.parse(stored)
    }
  }

  function saveCart() {
    localStorage.setItem('cart_items', JSON.stringify(items.value))
  }

  async function addItem(product: { id: string; name: string; price: number; image: string; stock: number }) {
    const existing = items.value.find(item => item.productId === product.id)
    
    if (existing) {
      if (existing.quantity < product.stock) {
        existing.quantity++
      }
    } else {
      items.value.push({
        productId: product.id,
        name: product.name,
        price: product.price,
        quantity: 1,
        image: product.image,
        maxStock: product.stock
      })
    }
    
    saveCart()
    return { success: true }
  }

  function updateQuantity(productId: string, quantity: number) {
    const item = items.value.find(i => i.productId === productId)
    if (item) {
      if (quantity <= 0) {
        removeItem(productId)
      } else if (quantity <= item.maxStock) {
        item.quantity = quantity
        saveCart()
      }
    }
  }

  function removeItem(productId: string) {
    items.value = items.value.filter(item => item.productId !== productId)
    saveCart()
  }

  function clearCart() {
    items.value = []
    localStorage.removeItem('cart_items')
  }

  async function syncWithServer() {
    loading.value = true
    try {
      await cartService.sync(items.value)
    } catch (error) {
      console.error('Failed to sync cart:', error)
    } finally {
      loading.value = false
    }
  }

  return {
    items,
    loading,
    totalItems,
    subtotal,
    tax,
    shipping,
    total,
    initializeCart,
    addItem,
    updateQuantity,
    removeItem,
    clearCart,
    syncWithServer
  }
})
