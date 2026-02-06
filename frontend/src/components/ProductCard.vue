<template>
  <article class="product-card" @click="navigateToProduct">
    <!-- Image -->
    <div class="product-card__image">
      <img :src="product.image" :alt="product.name" loading="lazy">
      
      <!-- Badges -->
      <div class="product-card__badges">
        <span v-if="product.isNew" class="badge badge--primary">New</span>
        <span v-if="product.discount" class="badge badge--secondary">
          -{{ product.discount }}%
        </span>
      </div>

      <!-- Quick Actions -->
      <div class="product-card__actions">
        <button class="action-btn" @click.stop="addToWishlist" aria-label="Add to wishlist">
          <span class="material-icons-outlined">favorite_border</span>
        </button>
        <button class="action-btn" @click.stop="quickView" aria-label="Quick view">
          <span class="material-icons-outlined">visibility</span>
        </button>
      </div>
    </div>

    <!-- Content -->
    <div class="product-card__content">
      <span class="product-card__category">{{ product.category }}</span>
      <h3 class="product-card__name">{{ product.name }}</h3>
      
      <!-- Rating -->
      <div class="product-card__rating">
        <div class="stars">
          <span 
            v-for="i in 5" 
            :key="i" 
            class="material-icons-outlined"
            :class="{ filled: i <= Math.round(product.rating) }"
          >
            star
          </span>
        </div>
        <span class="count">({{ product.reviewCount }})</span>
      </div>

      <!-- Price -->
      <div class="product-card__price">
        <span class="current">${{ formatPrice(product.price) }}</span>
        <span v-if="product.originalPrice" class="original">
          ${{ formatPrice(product.originalPrice) }}
        </span>
      </div>

      <!-- Add to Cart -->
      <button 
        class="product-card__cart-btn btn btn--primary"
        :disabled="!product.inStock || loading"
        @click.stop="handleAddToCart"
      >
        <span v-if="loading" class="loading-spinner"></span>
        <template v-else>
          <span class="material-icons-outlined">shopping_bag</span>
          {{ product.inStock ? 'Add to Cart' : 'Out of Stock' }}
        </template>
      </button>
    </div>
  </article>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useCartStore } from '@/stores/cart'
import { useToastStore } from '@/stores/toast'

export interface Product {
  id: string
  name: string
  price: number
  originalPrice?: number
  image: string
  category: string
  rating: number
  reviewCount: number
  inStock: boolean
  stock: number
  isNew?: boolean
  discount?: number
}

const props = defineProps<{
  product: Product
}>()

const emit = defineEmits<{
  (e: 'quick-view', product: Product): void
}>()

const router = useRouter()
const cartStore = useCartStore()
const toast = useToastStore()
const loading = ref(false)

function formatPrice(price: number): string {
  return price.toFixed(2)
}

function navigateToProduct() {
  router.push(`/product/${props.product.id}`)
}

async function handleAddToCart() {
  if (!props.product.inStock) return
  
  loading.value = true
  try {
    await cartStore.addItem({
      id: props.product.id,
      name: props.product.name,
      price: props.product.price,
      image: props.product.image,
      stock: props.product.stock
    })
    toast.success(`${props.product.name} added to cart!`)
  } catch (error) {
    toast.error('Failed to add item to cart')
  } finally {
    loading.value = false
  }
}

function addToWishlist() {
  toast.info('Added to wishlist!')
}

function quickView() {
  emit('quick-view', props.product)
}
</script>

<style lang="scss" scoped>
.product-card {
  background: $surface;
  border: 1px solid rgba(255, 255, 255, 0.08);
  border-radius: $radius-lg;
  overflow: hidden;
  cursor: pointer;
  transition: all 0.3s ease;

  &:hover {
    transform: translateY(-8px);
    border-color: rgba(168, 85, 247, 0.3);
    box-shadow: 0 20px 40px rgba(0, 0, 0, 0.4), $shadow-glow;

    .product-card__image img {
      transform: scale(1.08);
    }

    .product-card__actions {
      opacity: 1;
      transform: translateX(0);
    }
  }

  &__image {
    position: relative;
    aspect-ratio: 1;
    overflow: hidden;
    background: linear-gradient(135deg, rgba(168, 85, 247, 0.1), rgba(20, 184, 166, 0.1));

    img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      transition: transform 0.4s ease;
    }
  }

  &__badges {
    position: absolute;
    top: 12px;
    left: 12px;
    display: flex;
    flex-direction: column;
    gap: 6px;
  }

  &__actions {
    position: absolute;
    top: 12px;
    right: 12px;
    display: flex;
    flex-direction: column;
    gap: 8px;
    opacity: 0;
    transform: translateX(10px);
    transition: all 0.3s ease;

    .action-btn {
      width: 40px;
      height: 40px;
      display: flex;
      align-items: center;
      justify-content: center;
      background: rgba(30, 27, 46, 0.9);
      backdrop-filter: blur(10px);
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-radius: 50%;
      color: $text-secondary;
      transition: all 0.2s;

      .material-icons-outlined {
        font-size: 18px;
      }

      &:hover {
        background: $primary-600;
        color: white;
        transform: scale(1.1);
      }
    }
  }

  &__content {
    padding: 20px;
  }

  &__category {
    display: inline-block;
    font-size: 0.75rem;
    font-weight: 600;
    color: $secondary-400;
    text-transform: uppercase;
    letter-spacing: 1px;
    margin-bottom: 8px;
  }

  &__name {
    font-size: 1.05rem;
    font-weight: 600;
    color: $text-primary;
    margin-bottom: 10px;
    display: -webkit-box;
    -webkit-line-clamp: 2;
    -webkit-box-orient: vertical;
    overflow: hidden;
  }

  &__rating {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-bottom: 12px;

    .stars {
      display: flex;
      gap: 2px;

      .material-icons-outlined {
        font-size: 16px;
        color: $gray-600;

        &.filled {
          color: $warning;
        }
      }
    }

    .count {
      font-size: 0.8rem;
      color: $text-muted;
    }
  }

  &__price {
    display: flex;
    align-items: center;
    gap: 10px;
    margin-bottom: 16px;

    .current {
      font-size: 1.3rem;
      font-weight: 700;
      color: $text-primary;
    }

    .original {
      font-size: 0.95rem;
      color: $text-muted;
      text-decoration: line-through;
    }
  }

  &__cart-btn {
    width: 100%;
    gap: 8px;

    .material-icons-outlined {
      font-size: 18px;
    }

    .loading-spinner {
      width: 18px;
      height: 18px;
      border: 2px solid rgba(255, 255, 255, 0.3);
      border-top-color: white;
      border-radius: 50%;
      animation: spin 0.8s linear infinite;
    }
  }
}

@keyframes spin {
  to { transform: rotate(360deg); }
}
</style>
