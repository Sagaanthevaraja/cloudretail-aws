import { setActivePinia, createPinia } from 'pinia'
import { describe, it, expect, beforeEach, vi } from 'vitest'
import { useCartStore } from './cart'

// Mock local storage
const localStorageMock = (() => {
  let store: Record<string, string> = {}
  return {
    getItem: (key: string) => store[key] || null,
    setItem: (key: string, value: string) => {
      store[key] = value.toString()
    },
    clear: () => {
      store = {}
    }
  }
})()

// Polyfill window and localStorage for Node environment
if (typeof window === 'undefined') {
  (global as any).window = global;
  (global as any).localStorage = localStorageMock;
} else {
  Object.defineProperty(window, 'localStorage', {
    value: localStorageMock
  })
}

describe('Cart Store', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    localStorage.clear()
  })

  it('initializes with empty items', () => {
    const cart = useCartStore()
    expect(cart.items).toHaveLength(0)
    expect(cart.totalItems).toBe(0)
  })

  it('adds items correctly', async () => {
    const cart = useCartStore()
    const product = {
      id: 'p1',
      name: 'Test Product',
      price: 100,
      image: 'test.jpg',
      stock: 10
    }

    await cart.addItem(product)

    expect(cart.items).toHaveLength(1)
    expect(cart.items[0].productId).toBe('p1')
    expect(cart.items[0].quantity).toBe(1)
    expect(cart.totalItems).toBe(1)
  })

  it('calculates totals correctly', async () => {
    const cart = useCartStore()
    const product = {
      id: 'p1',
      name: 'Test Product',
      price: 100,
      image: 'test.jpg',
      stock: 10
    }

    // Add 2 items
    await cart.addItem(product)
    await cart.addItem(product)

    // Subtotal: 200
    // Tax (8%): 16
    // Shipping (>100): 0
    // Total: 216
    
    expect(cart.subtotal).toBe(200)
    expect(cart.tax).toBe(16)
    expect(cart.shipping).toBe(0)
    expect(cart.total).toBe(216)
  })
})
