<template>
  <div class="orders">
    <div class="container">
      <h1 class="page-title">Order History</h1>

      <div v-if="loading" class="loading-state">
        <div v-for="i in 3" :key="i" class="skeleton-order">
          <div class="skeleton skeleton--header"></div>
          <div class="skeleton skeleton--items"></div>
        </div>
      </div>

      <div v-else-if="orders.length === 0" class="empty-state">
        <div class="empty-icon">
          <span class="material-icons-outlined">receipt_long</span>
        </div>
        <h2>No orders yet</h2>
        <p>When you place orders, they'll appear here.</p>
        <RouterLink to="/catalog" class="btn btn--primary">
          Start Shopping
        </RouterLink>
      </div>

      <div v-else class="orders-list">
        <div 
          v-for="order in orders" 
          :key="order.id"
          class="order-card"
        >
          <div class="order-card__header">
            <div class="order-info">
              <span class="order-number">Order #{{ order.id }}</span>
              <span class="order-date">{{ formatDate(order.date) }}</span>
            </div>
            <div class="order-status" :class="order.status.toLowerCase()">
              {{ order.status }}
            </div>
          </div>

          <div class="order-card__items">
            <div 
              v-for="item in order.items.slice(0, showAll[order.id] ? order.items.length : 2)" 
              :key="item.id"
              class="order-item"
            >
              <div class="item-image">
                <img :src="item.image" :alt="item.name">
              </div>
              <div class="item-details">
                <span class="item-name">{{ item.name }}</span>
                <span class="item-meta">Qty: {{ item.quantity }} × ${{ item.price.toFixed(2) }}</span>
              </div>
              <span class="item-total">${{ (item.quantity * item.price).toFixed(2) }}</span>
            </div>

            <button 
              v-if="order.items.length > 2"
              class="show-more-btn"
              @click="toggleShowAll(order.id)"
            >
              {{ showAll[order.id] ? 'Show less' : `Show ${order.items.length - 2} more items` }}
            </button>
          </div>

          <div class="order-card__footer">
            <div class="order-summary">
              <span class="total-label">Total:</span>
              <span class="total-amount">${{ order.total.toFixed(2) }}</span>
            </div>
            <div class="order-actions">
              <button class="btn btn--outline btn--sm">
                <span class="material-icons-outlined">visibility</span>
                View Details
              </button>
              <button 
                v-if="order.status === 'Delivered'"
                class="btn btn--ghost btn--sm"
              >
                <span class="material-icons-outlined">refresh</span>
                Reorder
              </button>
              <button 
                v-if="order.status === 'Shipped'"
                class="btn btn--ghost btn--sm"
              >
                <span class="material-icons-outlined">local_shipping</span>
                Track
              </button>
            </div>
          </div>

          <!-- Progress Timeline -->
          <div v-if="order.status !== 'Cancelled'" class="order-timeline">
            <div 
              class="timeline-step"
              :class="{ completed: getStepStatus(order.status, 'Confirmed') }"
            >
              <div class="step-icon">
                <span class="material-icons-outlined">check_circle</span>
              </div>
              <span>Confirmed</span>
            </div>
            <div class="timeline-connector" :class="{ completed: getStepStatus(order.status, 'Processing') }"></div>
            <div 
              class="timeline-step"
              :class="{ completed: getStepStatus(order.status, 'Processing') }"
            >
              <div class="step-icon">
                <span class="material-icons-outlined">inventory</span>
              </div>
              <span>Processing</span>
            </div>
            <div class="timeline-connector" :class="{ completed: getStepStatus(order.status, 'Shipped') }"></div>
            <div 
              class="timeline-step"
              :class="{ completed: getStepStatus(order.status, 'Shipped') }"
            >
              <div class="step-icon">
                <span class="material-icons-outlined">local_shipping</span>
              </div>
              <span>Shipped</span>
            </div>
            <div class="timeline-connector" :class="{ completed: getStepStatus(order.status, 'Delivered') }"></div>
            <div 
              class="timeline-step"
              :class="{ completed: getStepStatus(order.status, 'Delivered') }"
            >
              <div class="step-icon">
                <span class="material-icons-outlined">home</span>
              </div>
              <span>Delivered</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { transactionService } from '@/services/api'

interface OrderItem {
  id: string
  name: string
  image: string
  price: number
  quantity: number
}

interface Order {
  id: string
  date: string
  status: 'Pending' | 'Confirmed' | 'Processing' | 'Shipped' | 'Delivered' | 'Cancelled'
  items: OrderItem[]
  total: number
}

const loading = ref(true)
const orders = ref<Order[]>([])
const showAll = reactive<Record<string, boolean>>({})

const statusOrder = ['Pending', 'Confirmed', 'Processing', 'Shipped', 'Delivered']

function getStepStatus(orderStatus: string, step: string): boolean {
  const orderIndex = statusOrder.indexOf(orderStatus)
  const stepIndex = statusOrder.indexOf(step)
  return stepIndex <= orderIndex
}

function formatDate(dateStr: string): string {
  const date = new Date(dateStr)
  return date.toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  })
}

function toggleShowAll(orderId: string) {
  showAll[orderId] = !showAll[orderId]
}

onMounted(async () => {
  try {
    const response = await transactionService.getOrders()
    // Map API response to Order interface
    if (Array.isArray(response)) {
      orders.value = response.map((order: any) => ({
        id: order.id || order.orderNumber || `ORD-${order.id}`,
        date: order.createdAt || order.date,
        status: order.status || 'Pending',
        items: (order.items || []).map((item: any) => ({
          id: String(item.id || item.productId),
          name: item.productName || item.name || 'Product',
          image: item.imageUrl || 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=200',
          price: item.unitPrice || item.price || 0,
          quantity: item.quantity || 1
        })),
        total: order.totalAmount || order.total || 0
      }))
    }
  } catch (error) {
    console.error('Failed to load orders:', error)
    orders.value = []
  } finally {
    loading.value = false
  }
})
</script>

<style lang="scss" scoped>
.orders {
  padding: 40px 0 80px;
}

.page-title {
  font-family: 'Poppins', sans-serif;
  font-size: 2rem;
  font-weight: 700;
  color: $text-primary;
  margin-bottom: 40px;
}

.empty-state {
  text-align: center;
  padding: 80px 20px;

  .empty-icon {
    width: 120px;
    height: 120px;
    background: $surface-light;
    border-radius: 50%;
    display: flex;
    align-items: center;
    justify-content: center;
    margin: 0 auto 32px;

    .material-icons-outlined {
      font-size: 48px;
      color: $text-muted;
    }
  }

  h2 {
    font-family: 'Poppins', sans-serif;
    font-size: 1.5rem;
    font-weight: 600;
    color: $text-primary;
    margin-bottom: 12px;
  }

  p {
    color: $text-muted;
    margin-bottom: 32px;
  }
}

.loading-state {
  display: flex;
  flex-direction: column;
  gap: 24px;

  .skeleton-order {
    background: $surface-light;
    border-radius: $radius-xl;
    padding: 24px;
  }

  .skeleton {
    background: linear-gradient(90deg, rgba(255, 255, 255, 0.05) 0%, rgba(255, 255, 255, 0.1) 50%, rgba(255, 255, 255, 0.05) 100%);
    background-size: 200% 100%;
    animation: shimmer 1.5s infinite;
    border-radius: $radius-md;

    &--header {
      height: 48px;
      margin-bottom: 20px;
    }

    &--items {
      height: 150px;
    }
  }
}

@keyframes shimmer {
  0% { background-position: 200% 0; }
  100% { background-position: -200% 0; }
}

.orders-list {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.order-card {
  background: $surface-light;
  border-radius: $radius-xl;
  overflow: hidden;

  &__header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 20px 24px;
    background: rgba(255, 255, 255, 0.02);
    border-bottom: 1px solid rgba(255, 255, 255, 0.05);

    .order-info {
      display: flex;
      flex-direction: column;
      gap: 4px;

      .order-number {
        color: $text-primary;
        font-weight: 600;
        font-size: 1.05rem;
      }

      .order-date {
        color: $text-muted;
        font-size: 0.85rem;
      }
    }

    .order-status {
      padding: 8px 16px;
      border-radius: $radius-full;
      font-size: 0.8rem;
      font-weight: 600;
      text-transform: uppercase;

      &.confirmed {
        background: rgba(168, 85, 247, 0.2);
        color: $primary-400;
      }

      &.processing {
        background: rgba(245, 158, 11, 0.2);
        color: #f59e0b;
      }

      &.shipped {
        background: rgba(59, 130, 246, 0.2);
        color: #3b82f6;
      }

      &.delivered {
        background: rgba(34, 197, 94, 0.2);
        color: $success;
      }

      &.cancelled {
        background: rgba(239, 68, 68, 0.2);
        color: $error;
      }
    }
  }

  &__items {
    padding: 20px 24px;
  }

  &__footer {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 20px 24px;
    border-top: 1px solid rgba(255, 255, 255, 0.05);

    @media (max-width: 600px) {
      flex-direction: column;
      gap: 16px;
    }

    .order-summary {
      display: flex;
      align-items: center;
      gap: 12px;

      .total-label {
        color: $text-muted;
      }

      .total-amount {
        font-family: 'Poppins', sans-serif;
        font-size: 1.25rem;
        font-weight: 600;
        color: $text-primary;
      }
    }

    .order-actions {
      display: flex;
      gap: 10px;

      .btn {
        display: inline-flex;
        gap: 6px;

        .material-icons-outlined {
          font-size: 18px;
        }
      }
    }
  }
}

.order-item {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 16px 0;
  border-bottom: 1px solid rgba(255, 255, 255, 0.03);

  &:last-of-type {
    border-bottom: none;
  }

  .item-image {
    width: 64px;
    height: 64px;
    border-radius: $radius-md;
    overflow: hidden;

    img {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }
  }

  .item-details {
    flex: 1;

    .item-name {
      display: block;
      color: $text-primary;
      font-weight: 500;
      margin-bottom: 4px;
    }

    .item-meta {
      color: $text-muted;
      font-size: 0.85rem;
    }
  }

  .item-total {
    color: $text-primary;
    font-weight: 600;
  }
}

.show-more-btn {
  width: 100%;
  padding: 12px;
  background: none;
  border: 1px dashed rgba(255, 255, 255, 0.1);
  border-radius: $radius-md;
  color: $primary-400;
  font-size: 0.9rem;
  cursor: pointer;
  margin-top: 12px;
  transition: all 0.2s;

  &:hover {
    background: rgba(168, 85, 247, 0.1);
    border-color: rgba(168, 85, 247, 0.3);
  }
}

.order-timeline {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 24px;
  background: $dark-200;

  @media (max-width: 600px) {
    padding: 16px;
    overflow-x: auto;
  }

  .timeline-step {
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 8px;

    .step-icon {
      width: 40px;
      height: 40px;
      background: rgba(255, 255, 255, 0.05);
      border-radius: 50%;
      display: flex;
      align-items: center;
      justify-content: center;
      color: $text-muted;
      transition: all 0.2s;

      .material-icons-outlined {
        font-size: 20px;
      }
    }

    span {
      color: $text-muted;
      font-size: 0.75rem;
      white-space: nowrap;
    }

    &.completed {
      .step-icon {
        background: rgba(34, 197, 94, 0.2);
        color: $success;
      }

      span {
        color: $success;
      }
    }
  }

  .timeline-connector {
    flex: 1;
    height: 2px;
    background: rgba(255, 255, 255, 0.1);
    margin: 0 8px;
    margin-bottom: 28px;

    &.completed {
      background: $success;
    }
  }
}
</style>
