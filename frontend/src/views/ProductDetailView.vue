<template>
  <div class="product-detail" v-if="product">
    <div class="container">
      <nav class="breadcrumb">
        <RouterLink to="/">Home</RouterLink>
        <span class="separator">/</span>
        <RouterLink to="/catalog">Catalog</RouterLink>
        <span class="separator">/</span>
        <RouterLink :to="`/catalog?category=${product.category}`">{{ product.category }}</RouterLink>
        <span class="separator">/</span>
        <span>{{ product.name }}</span>
      </nav>

      <div class="product-detail__grid">
        <!-- Image Gallery -->
        <div class="product-detail__gallery">
          <div class="gallery__main">
            <img :src="selectedImage" :alt="product.name" class="main-image">
            <button 
              v-if="product.images.length > 1"
              class="gallery-nav gallery-nav--prev"
              @click="prevImage"
            >
              <span class="material-icons-outlined">chevron_left</span>
            </button>
            <button 
              v-if="product.images.length > 1"
              class="gallery-nav gallery-nav--next"
              @click="nextImage"
            >
              <span class="material-icons-outlined">chevron_right</span>
            </button>
            <div v-if="product.discount" class="discount-badge">
              -{{ product.discount }}%
            </div>
          </div>
          <div class="gallery__thumbs" v-if="product.images.length > 1">
            <button 
              v-for="(img, idx) in product.images" 
              :key="idx"
              class="thumb"
              :class="{ 'thumb--active': selectedImageIndex === idx }"
              @click="selectedImageIndex = idx"
            >
              <img :src="img" :alt="`${product.name} - ${idx + 1}`">
            </button>
          </div>
        </div>

        <!-- Product Info -->
        <div class="product-detail__info">
          <div class="product-badges">
            <span v-if="product.isNew" class="badge badge--new">New</span>
            <span v-if="product.isBestseller" class="badge badge--bestseller">Bestseller</span>
            <span v-if="product.stock < 10 && product.stock > 0" class="badge badge--limited">
              Limited Stock
            </span>
          </div>

          <h1 class="product-name">{{ product.name }}</h1>

          <div class="product-meta">
            <div class="rating">
              <div class="stars">
                <span 
                  v-for="i in 5" 
                  :key="i" 
                  class="star"
                  :class="{ filled: i <= Math.round(product.rating) }"
                >★</span>
              </div>
              <span class="rating-count">{{ product.rating }} ({{ product.reviewCount }} reviews)</span>
            </div>
            <span class="sku">SKU: {{ product.sku }}</span>
          </div>

          <div class="product-price">
            <span class="current-price">${{ product.price.toFixed(2) }}</span>
            <span v-if="product.originalPrice" class="original-price">
              ${{ product.originalPrice.toFixed(2) }}
            </span>
          </div>

          <p class="product-description">{{ product.description }}</p>

          <!-- Variants -->
          <div v-if="product.colors?.length" class="variant-group">
            <label>Color: <span class="selected-value">{{ selectedColor }}</span></label>
            <div class="color-options">
              <button 
                v-for="color in product.colors" 
                :key="color"
                class="color-swatch"
                :class="{ active: selectedColor === color }"
                :style="{ background: getColorCode(color) }"
                :title="color"
                @click="selectedColor = color"
              >
                <span class="material-icons-outlined" v-if="selectedColor === color">check</span>
              </button>
            </div>
          </div>

          <div v-if="product.sizes?.length" class="variant-group">
            <label>Size: <span class="selected-value">{{ selectedSize }}</span></label>
            <div class="size-options">
              <button 
                v-for="size in product.sizes" 
                :key="size"
                class="size-btn"
                :class="{ active: selectedSize === size }"
                @click="selectedSize = size"
              >
                {{ size }}
              </button>
            </div>
          </div>

          <!-- Quantity -->
          <div class="quantity-section">
            <label>Quantity</label>
            <div class="quantity-controls">
              <button 
                class="qty-btn" 
                @click="quantity > 1 && quantity--"
                :disabled="quantity <= 1"
              >
                <span class="material-icons-outlined">remove</span>
              </button>
              <input 
                type="number" 
                v-model.number="quantity" 
                min="1" 
                :max="product.stock"
              >
              <button 
                class="qty-btn" 
                @click="quantity < product.stock && quantity++"
                :disabled="quantity >= product.stock"
              >
                <span class="material-icons-outlined">add</span>
              </button>
            </div>
            <span class="stock-info" :class="{ 'low-stock': product.stock < 10 }">
              {{ product.stock }} items available
            </span>
          </div>

          <!-- Actions -->
          <div class="product-actions">
            <button 
              class="btn btn--primary btn--lg add-to-cart"
              :disabled="product.stock === 0 || addingToCart"
              @click="handleAddToCart"
            >
              <span v-if="addingToCart" class="loading-spinner"></span>
              <template v-else>
                <span class="material-icons-outlined">shopping_cart</span>
                {{ product.stock === 0 ? 'Out of Stock' : 'Add to Cart' }}
              </template>
            </button>
            <button class="btn btn--outline btn--icon wishlist-btn">
              <span class="material-icons-outlined">favorite_border</span>
            </button>
          </div>

          <!-- Features -->
          <div class="product-features">
            <div class="feature">
              <span class="material-icons-outlined">local_shipping</span>
              <span>Free shipping on orders over $50</span>
            </div>
            <div class="feature">
              <span class="material-icons-outlined">cached</span>
              <span>30-day return policy</span>
            </div>
            <div class="feature">
              <span class="material-icons-outlined">verified_user</span>
              <span>2-year warranty</span>
            </div>
          </div>
        </div>
      </div>

      <!-- Tabs -->
      <div class="product-tabs">
        <div class="tabs-header">
          <button 
            v-for="tab in tabs" 
            :key="tab.id"
            class="tab-btn"
            :class="{ active: activeTab === tab.id }"
            @click="activeTab = tab.id"
          >
            {{ tab.label }}
          </button>
        </div>
        <div class="tabs-content">
          <div v-if="activeTab === 'description'" class="tab-panel">
            <h3>Product Description</h3>
            <p>{{ product.fullDescription }}</p>
          </div>
          <div v-if="activeTab === 'specifications'" class="tab-panel">
            <h3>Specifications</h3>
            <table class="specs-table">
              <tr v-for="(value, key) in product.specifications" :key="key">
                <th>{{ key }}</th>
                <td>{{ value }}</td>
              </tr>
            </table>
          </div>
          <div v-if="activeTab === 'reviews'" class="tab-panel">
            <div class="reviews-header">
              <h3>Customer Reviews</h3>
              <button class="btn btn--outline">Write a Review</button>
            </div>
            <div class="reviews-list">
              <div v-for="review in reviews" :key="review.id" class="review">
                <div class="review__header">
                  <div class="review__author">
                    <div class="avatar">{{ review.author[0] }}</div>
                    <div>
                      <span class="name">{{ review.author }}</span>
                      <span class="date">{{ review.date }}</span>
                    </div>
                  </div>
                  <div class="review__rating">
                    <span 
                      v-for="i in 5" 
                      :key="i" 
                      class="star"
                      :class="{ filled: i <= review.rating }"
                    >★</span>
                  </div>
                </div>
                <h4>{{ review.title }}</h4>
                <p>{{ review.content }}</p>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Related Products -->
      <section class="related-products">
        <h2>You May Also Like</h2>
        <div class="products-grid">
          <ProductCard 
            v-for="item in relatedProducts" 
            :key="item.id" 
            :product="item"
          />
        </div>
      </section>
    </div>
  </div>

  <!-- Loading State -->
  <div v-else class="product-detail__loading">
    <div class="container">
      <div class="skeleton-grid">
        <div class="skeleton skeleton--image"></div>
        <div class="skeleton-info">
          <div class="skeleton skeleton--title"></div>
          <div class="skeleton skeleton--text"></div>
          <div class="skeleton skeleton--text short"></div>
          <div class="skeleton skeleton--price"></div>
          <div class="skeleton skeleton--button"></div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import ProductCard from '@/components/ProductCard.vue'
import { useCartStore } from '@/stores/cart'
import { useToastStore } from '@/stores/toast'
import { catalogService } from '@/services/api'

const route = useRoute()
const router = useRouter()
const cartStore = useCartStore()
const toast = useToastStore()

const product = ref<any>(null)
const loading = ref(true)
const selectedImageIndex = ref(0)
const selectedColor = ref('')
const selectedSize = ref('')
const quantity = ref(1)
const addingToCart = ref(false)
const activeTab = ref('description')

const tabs = [
  { id: 'description', label: 'Description' },
  { id: 'specifications', label: 'Specifications' },
  { id: 'reviews', label: 'Reviews' }
]

const selectedImage = computed(() => {
  return product.value?.images[selectedImageIndex.value] || ''
})

// Mock reviews
const reviews = [
  {
    id: 1,
    author: 'John Doe',
    date: 'January 15, 2024',
    rating: 5,
    title: 'Excellent product!',
    content: 'Absolutely love this product. The quality is outstanding and it exceeded my expectations. Would definitely recommend to others.'
  },
  {
    id: 2,
    author: 'Sarah Smith',
    date: 'January 10, 2024',
    rating: 4,
    title: 'Great value for money',
    content: 'Very satisfied with my purchase. Good quality and fast shipping. Only giving 4 stars because packaging could be better.'
  },
  {
    id: 3,
    author: 'Mike Johnson',
    date: 'January 5, 2024',
    rating: 5,
    title: 'Best purchase this year',
    content: 'This is exactly what I was looking for. Perfect fit and amazing quality. Will be buying more!'
  }
]

// Mock related products
const relatedProducts = ref([
  {
    id: '2',
    name: 'Wireless Earbuds Pro',
    price: 149.99,
    image: 'https://images.unsplash.com/photo-1590658268037-6bf12165a8df?w=400',
    rating: 4.7,
    category: 'Electronics'
  },
  {
    id: '3',
    name: 'Smart Watch Series X',
    price: 399.99,
    originalPrice: 449.99,
    image: 'https://images.unsplash.com/photo-1546868871-7041f2a55e12?w=400',
    rating: 4.9,
    category: 'Electronics',
    discount: 11
  },
  {
    id: '4',
    name: 'Portable Charger 20000mAh',
    price: 49.99,
    image: 'https://images.unsplash.com/photo-1609091839311-d5365f9ff1c5?w=400',
    rating: 4.5,
    category: 'Electronics'
  },
  {
    id: '5',
    name: 'Bluetooth Speaker Mini',
    price: 79.99,
    image: 'https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=400',
    rating: 4.6,
    category: 'Electronics',
    isNew: true
  }
])

function getColorCode(color: string): string {
  const colors: Record<string, string> = {
    'Black': '#1a1a1a',
    'White': '#ffffff',
    'Silver': '#c0c0c0',
    'Gold': '#ffd700',
    'Rose Gold': '#b76e79',
    'Blue': '#3b82f6',
    'Red': '#ef4444',
    'Green': '#22c55e',
    'Purple': '#a855f7'
  }
  return colors[color] || color
}

function prevImage() {
  if (product.value) {
    const len = product.value.images.length
    selectedImageIndex.value = (selectedImageIndex.value - 1 + len) % len
  }
}

function nextImage() {
  if (product.value) {
    selectedImageIndex.value = (selectedImageIndex.value + 1) % product.value.images.length
  }
}

async function handleAddToCart() {
  if (!product.value || product.value.stock === 0) return

  addingToCart.value = true
  try {
    await cartStore.addItem({
      productId: product.value.id,
      name: product.value.name,
      price: product.value.price,
      image: product.value.images[0],
      quantity: quantity.value,
      color: selectedColor.value,
      size: selectedSize.value
    })
    toast.success(`${product.value.name} added to cart!`)
  } catch (error) {
    toast.error('Failed to add item to cart')
  } finally {
    addingToCart.value = false
  }
}

onMounted(async () => {
  await loadProduct()
})

// Watch for route changes to load new product
watch(() => route.params.id, async (newId) => {
  if (newId) {
    await loadProduct()
  }
})

async function loadProduct() {
  loading.value = true
  try {
    const productId = route.params.id as string
    const response = await catalogService.getProduct(productId)
    
    // Map backend response to frontend format
    product.value = {
      id: response.id,
      name: response.name,
      price: response.price,
      originalPrice: response.price > 100 ? response.price * 1.15 : undefined, // simulate discount
      discount: response.price > 100 ? 15 : undefined,
      description: response.description,
      fullDescription: response.description,
      images: response.imageUrl ? [response.imageUrl] : ['https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800'],
      category: response.category,
      sku: response.sku || `SKU-${response.id}`,
      rating: 4.5 + Math.random() * 0.5, // Random rating between 4.5-5.0
      reviewCount: Math.floor(Math.random() * 500) + 100,
      stock: response.stock,
      isNew: new Date(response.createdAt) > new Date(Date.now() - 7 * 24 * 60 * 60 * 1000),
      isBestseller: response.stock < 50,
      colors: ['Black', 'White', 'Silver'],
      sizes: [],
      specifications: {
        'Brand': response.brand || 'CloudRetail',
        'Category': response.category,
        'SKU': response.sku || `SKU-${response.id}`,
        'In Stock': response.stock > 0 ? 'Yes' : 'No',
        'Stock Quantity': response.stock.toString()
      }
    }

    if (product.value.colors?.length) {
      selectedColor.value = product.value.colors[0]
    }
    if (product.value.sizes?.length) {
      selectedSize.value = product.value.sizes[0]
    }
  } catch (error) {
    console.error('Failed to load product:', error)
    toast.error('Failed to load product details')
    router.push('/catalog')
  } finally {
    loading.value = false
  }
}
</script>

<style lang="scss" scoped>
.product-detail {
  padding: 40px 0 80px;

  .breadcrumb {
    display: flex;
    align-items: center;
    gap: 8px;
    font-size: 0.9rem;
    margin-bottom: 32px;
    flex-wrap: wrap;

    a {
      color: $text-muted;
      transition: color 0.2s;

      &:hover {
        color: $primary-400;
      }
    }

    .separator {
      color: $text-muted;
      opacity: 0.5;
    }

    span:last-child {
      color: $text-secondary;
    }
  }

  &__grid {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 60px;
    margin-bottom: 80px;

    @media (max-width: 1024px) {
      grid-template-columns: 1fr;
      gap: 40px;
    }
  }

  &__gallery {
    .gallery__main {
      position: relative;
      aspect-ratio: 1;
      background: $surface-light;
      border-radius: $radius-xl;
      overflow: hidden;
      margin-bottom: 16px;

      .main-image {
        width: 100%;
        height: 100%;
        object-fit: cover;
      }

      .discount-badge {
        position: absolute;
        top: 20px;
        left: 20px;
        background: $error;
        color: white;
        padding: 8px 16px;
        border-radius: $radius-full;
        font-weight: 600;
        font-size: 0.9rem;
      }
    }

    .gallery-nav {
      position: absolute;
      top: 50%;
      transform: translateY(-50%);
      width: 44px;
      height: 44px;
      background: rgba(0, 0, 0, 0.5);
      border: none;
      border-radius: 50%;
      color: white;
      display: flex;
      align-items: center;
      justify-content: center;
      cursor: pointer;
      transition: all 0.2s;
      opacity: 0;

      &:hover {
        background: rgba(0, 0, 0, 0.7);
      }

      &--prev { left: 16px; }
      &--next { right: 16px; }
    }

    .gallery__main:hover .gallery-nav {
      opacity: 1;
    }

    .gallery__thumbs {
      display: flex;
      gap: 12px;

      .thumb {
        width: 80px;
        height: 80px;
        border-radius: $radius-md;
        overflow: hidden;
        border: 2px solid transparent;
        cursor: pointer;
        transition: all 0.2s;

        img {
          width: 100%;
          height: 100%;
          object-fit: cover;
        }

        &:hover {
          border-color: rgba(168, 85, 247, 0.5);
        }

        &--active {
          border-color: $primary-500;
        }
      }
    }
  }

  &__info {
    .product-badges {
      display: flex;
      gap: 10px;
      margin-bottom: 16px;
    }

    .badge {
      padding: 6px 12px;
      border-radius: $radius-full;
      font-size: 0.75rem;
      font-weight: 600;
      text-transform: uppercase;

      &--new {
        background: rgba(20, 184, 166, 0.2);
        color: $secondary-400;
      }

      &--bestseller {
        background: rgba(168, 85, 247, 0.2);
        color: $primary-400;
      }

      &--limited {
        background: rgba(245, 158, 11, 0.2);
        color: #f59e0b;
      }
    }

    .product-name {
      font-family: 'Poppins', sans-serif;
      font-size: 2rem;
      font-weight: 700;
      color: $text-primary;
      margin-bottom: 16px;
      line-height: 1.2;
    }

    .product-meta {
      display: flex;
      align-items: center;
      gap: 24px;
      margin-bottom: 20px;
      flex-wrap: wrap;

      .rating {
        display: flex;
        align-items: center;
        gap: 10px;

        .stars {
          display: flex;
          gap: 2px;

          .star {
            color: rgba(255, 255, 255, 0.2);
            font-size: 1rem;

            &.filled {
              color: #fbbf24;
            }
          }
        }

        .rating-count {
          color: $text-secondary;
          font-size: 0.9rem;
        }
      }

      .sku {
        color: $text-muted;
        font-size: 0.85rem;
      }
    }

    .product-price {
      display: flex;
      align-items: baseline;
      gap: 16px;
      margin-bottom: 20px;

      .current-price {
        font-family: 'Poppins', sans-serif;
        font-size: 2.25rem;
        font-weight: 700;
        color: $text-primary;
      }

      .original-price {
        font-size: 1.25rem;
        color: $text-muted;
        text-decoration: line-through;
      }
    }

    .product-description {
      color: $text-secondary;
      line-height: 1.7;
      margin-bottom: 28px;
    }
  }
}

.variant-group {
  margin-bottom: 24px;

  label {
    display: block;
    color: $text-secondary;
    font-size: 0.9rem;
    margin-bottom: 12px;

    .selected-value {
      color: $text-primary;
      font-weight: 500;
    }
  }

  .color-options {
    display: flex;
    gap: 10px;

    .color-swatch {
      width: 40px;
      height: 40px;
      border-radius: 50%;
      border: 2px solid transparent;
      cursor: pointer;
      transition: all 0.2s;
      display: flex;
      align-items: center;
      justify-content: center;
      position: relative;

      &::before {
        content: '';
        position: absolute;
        inset: -4px;
        border-radius: 50%;
        border: 2px solid transparent;
        transition: border-color 0.2s;
      }

      .material-icons-outlined {
        font-size: 18px;
        color: white;
        text-shadow: 0 1px 3px rgba(0, 0, 0, 0.5);
      }

      &:hover::before {
        border-color: rgba(168, 85, 247, 0.5);
      }

      &.active::before {
        border-color: $primary-500;
      }
    }
  }

  .size-options {
    display: flex;
    gap: 10px;
    flex-wrap: wrap;

    .size-btn {
      min-width: 48px;
      height: 48px;
      padding: 0 16px;
      background: $surface-light;
      border: 2px solid rgba(255, 255, 255, 0.1);
      border-radius: $radius-md;
      color: $text-secondary;
      font-weight: 500;
      cursor: pointer;
      transition: all 0.2s;

      &:hover {
        border-color: rgba(168, 85, 247, 0.5);
        color: $text-primary;
      }

      &.active {
        background: rgba(168, 85, 247, 0.2);
        border-color: $primary-500;
        color: $primary-400;
      }
    }
  }
}

.quantity-section {
  margin-bottom: 28px;

  label {
    display: block;
    color: $text-secondary;
    font-size: 0.9rem;
    margin-bottom: 12px;
  }

  .quantity-controls {
    display: flex;
    align-items: center;
    gap: 4px;
    margin-bottom: 8px;

    .qty-btn {
      width: 44px;
      height: 44px;
      background: $surface-light;
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-radius: $radius-md;
      color: $text-secondary;
      display: flex;
      align-items: center;
      justify-content: center;
      cursor: pointer;
      transition: all 0.2s;

      &:hover:not(:disabled) {
        background: rgba(255, 255, 255, 0.1);
        color: $text-primary;
      }

      &:disabled {
        opacity: 0.5;
        cursor: not-allowed;
      }
    }

    input {
      width: 70px;
      height: 44px;
      background: $surface-light;
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-radius: $radius-md;
      color: $text-primary;
      text-align: center;
      font-size: 1rem;
      font-weight: 500;

      &::-webkit-inner-spin-button,
      &::-webkit-outer-spin-button {
        -webkit-appearance: none;
      }
    }
  }

  .stock-info {
    font-size: 0.85rem;
    color: $text-muted;

    &.low-stock {
      color: #f59e0b;
    }
  }
}

.product-actions {
  display: flex;
  gap: 12px;
  margin-bottom: 32px;

  .add-to-cart {
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 10px;

    .loading-spinner {
      width: 20px;
      height: 20px;
      border: 2px solid rgba(255, 255, 255, 0.3);
      border-top-color: white;
      border-radius: 50%;
      animation: spin 0.8s linear infinite;
    }
  }

  .wishlist-btn {
    width: 52px;
    flex-shrink: 0;
  }
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

.product-features {
  display: flex;
  flex-direction: column;
  gap: 16px;
  padding: 24px;
  background: $surface-light;
  border-radius: $radius-lg;

  .feature {
    display: flex;
    align-items: center;
    gap: 14px;
    color: $text-secondary;
    font-size: 0.9rem;

    .material-icons-outlined {
      color: $secondary-400;
    }
  }
}

.product-tabs {
  .tabs-header {
    display: flex;
    gap: 8px;
    border-bottom: 1px solid rgba(255, 255, 255, 0.1);
    margin-bottom: 32px;

    .tab-btn {
      padding: 16px 24px;
      background: none;
      border: none;
      color: $text-muted;
      font-size: 1rem;
      font-weight: 500;
      cursor: pointer;
      position: relative;
      transition: color 0.2s;

      &::after {
        content: '';
        position: absolute;
        bottom: -1px;
        left: 0;
        right: 0;
        height: 2px;
        background: $primary-500;
        opacity: 0;
        transition: opacity 0.2s;
      }

      &:hover {
        color: $text-secondary;
      }

      &.active {
        color: $primary-400;

        &::after {
          opacity: 1;
        }
      }
    }
  }

  .tabs-content {
    .tab-panel {
      h3 {
        font-family: 'Poppins', sans-serif;
        font-size: 1.3rem;
        font-weight: 600;
        color: $text-primary;
        margin-bottom: 20px;
      }

      p {
        color: $text-secondary;
        line-height: 1.8;
      }
    }
  }
}

.specs-table {
  width: 100%;
  border-collapse: collapse;

  tr {
    border-bottom: 1px solid rgba(255, 255, 255, 0.05);

    &:last-child {
      border-bottom: none;
    }
  }

  th, td {
    padding: 14px 0;
    text-align: left;
  }

  th {
    color: $text-muted;
    font-weight: 500;
    width: 200px;
  }

  td {
    color: $text-primary;
  }
}

.reviews-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 32px;
}

.reviews-list {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.review {
  padding: 24px;
  background: $surface-light;
  border-radius: $radius-lg;

  &__header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 16px;
  }

  &__author {
    display: flex;
    align-items: center;
    gap: 12px;

    .avatar {
      width: 44px;
      height: 44px;
      background: $gradient-primary;
      border-radius: 50%;
      display: flex;
      align-items: center;
      justify-content: center;
      color: white;
      font-weight: 600;
    }

    .name {
      display: block;
      color: $text-primary;
      font-weight: 500;
    }

    .date {
      font-size: 0.85rem;
      color: $text-muted;
    }
  }

  &__rating {
    .star {
      color: rgba(255, 255, 255, 0.2);
      font-size: 0.9rem;

      &.filled {
        color: #fbbf24;
      }
    }
  }

  h4 {
    color: $text-primary;
    margin-bottom: 8px;
  }

  p {
    color: $text-secondary;
    line-height: 1.6;
  }
}

.related-products {
  margin-top: 80px;

  h2 {
    font-family: 'Poppins', sans-serif;
    font-size: 1.75rem;
    font-weight: 700;
    color: $text-primary;
    margin-bottom: 32px;
  }

  .products-grid {
    display: grid;
    grid-template-columns: repeat(4, 1fr);
    gap: 24px;

    @media (max-width: 1200px) {
      grid-template-columns: repeat(3, 1fr);
    }

    @media (max-width: 768px) {
      grid-template-columns: repeat(2, 1fr);
    }

    @media (max-width: 480px) {
      grid-template-columns: 1fr;
    }
  }
}

// Loading skeleton
.product-detail__loading {
  padding: 40px 0;

  .skeleton-grid {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 60px;

    @media (max-width: 1024px) {
      grid-template-columns: 1fr;
    }
  }

  .skeleton {
    background: linear-gradient(90deg, $surface-light 0%, rgba(255, 255, 255, 0.1) 50%, $surface-light 100%);
    background-size: 200% 100%;
    animation: shimmer 1.5s infinite;
    border-radius: $radius-md;

    &--image {
      aspect-ratio: 1;
      border-radius: $radius-xl;
    }

    &--title {
      height: 40px;
      width: 80%;
      margin-bottom: 16px;
    }

    &--text {
      height: 20px;
      width: 100%;
      margin-bottom: 12px;

      &.short {
        width: 60%;
      }
    }

    &--price {
      height: 48px;
      width: 40%;
      margin: 24px 0;
    }

    &--button {
      height: 52px;
      width: 100%;
    }
  }

  .skeleton-info {
    padding-top: 40px;
  }
}

@keyframes shimmer {
  0% { background-position: 200% 0; }
  100% { background-position: -200% 0; }
}
</style>
