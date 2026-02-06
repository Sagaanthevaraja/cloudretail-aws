<template>
  <div class="catalog">
    <div class="container">
      <!-- Header -->
      <div class="catalog__header">
        <div class="catalog__breadcrumb">
          <RouterLink to="/">Home</RouterLink>
          <span class="separator">/</span>
          <span>Catalog</span>
        </div>
        <h1>Product Catalog</h1>
        <p>Discover our extensive collection of premium products</p>
      </div>

      <div class="catalog__main">
        <!-- Sidebar Filters -->
        <aside class="catalog__sidebar" :class="{ open: showFilters }">
          <div class="filter-header">
            <h3>Filters</h3>
            <button class="close-filters" @click="showFilters = false">
              <span class="material-icons-outlined">close</span>
            </button>
          </div>

          <!-- Categories -->
          <div class="filter-group">
            <h4>Categories</h4>
            <div class="filter-options">
              <label v-for="cat in categories" :key="cat" class="filter-checkbox">
                <input 
                  type="checkbox" 
                  :value="cat"
                  v-model="filters.categories"
                  @change="applyFilters"
                >
                <span class="checkmark"></span>
                {{ cat }}
              </label>
            </div>
          </div>

          <!-- Price Range -->
          <div class="filter-group">
            <h4>Price Range</h4>
            <div class="price-inputs">
              <div class="input-group">
                <label>Min</label>
                <input 
                  type="number" 
                  v-model.number="filters.minPrice"
                  placeholder="0"
                  @change="applyFilters"
                >
              </div>
              <span class="separator">-</span>
              <div class="input-group">
                <label>Max</label>
                <input 
                  type="number" 
                  v-model.number="filters.maxPrice"
                  placeholder="999"
                  @change="applyFilters"
                >
              </div>
            </div>
          </div>

          <!-- Rating -->
          <div class="filter-group">
            <h4>Rating</h4>
            <div class="filter-options">
              <label v-for="rating in [4, 3, 2, 1]" :key="rating" class="filter-radio">
                <input 
                  type="radio" 
                  :value="rating"
                  v-model="filters.minRating"
                  @change="applyFilters"
                >
                <span class="stars">
                  <span 
                    v-for="i in 5" 
                    :key="i"
                    class="material-icons-outlined"
                    :class="{ filled: i <= rating }"
                  >star</span>
                </span>
                & up
              </label>
            </div>
          </div>

          <!-- Availability -->
          <div class="filter-group">
            <h4>Availability</h4>
            <label class="filter-checkbox">
              <input 
                type="checkbox" 
                v-model="filters.inStockOnly"
                @change="applyFilters"
              >
              <span class="checkmark"></span>
              In Stock Only
            </label>
          </div>

          <button class="btn btn--outline clear-filters" @click="clearFilters">
            Clear All Filters
          </button>
        </aside>

        <!-- Products Area -->
        <main class="catalog__content">
          <!-- Toolbar -->
          <div class="catalog__toolbar">
            <button class="filter-toggle btn btn--ghost" @click="showFilters = true">
              <span class="material-icons-outlined">filter_list</span>
              Filters
            </button>

            <div class="toolbar-right">
              <div class="results-count">
                {{ filteredProducts.length }} products found
              </div>
              <select v-model="sortBy" @change="sortProducts" class="sort-select">
                <option value="featured">Featured</option>
                <option value="price-low">Price: Low to High</option>
                <option value="price-high">Price: High to Low</option>
                <option value="rating">Highest Rated</option>
                <option value="newest">Newest First</option>
              </select>
            </div>
          </div>

          <!-- Products Grid -->
          <div v-if="loading" class="products-grid">
            <div v-for="i in 8" :key="i" class="skeleton-card">
              <div class="skeleton skeleton--image"></div>
              <div class="skeleton skeleton--text"></div>
              <div class="skeleton skeleton--text skeleton--short"></div>
            </div>
          </div>

          <div v-else-if="filteredProducts.length === 0" class="no-products">
            <span class="material-icons-outlined">search_off</span>
            <h3>No products found</h3>
            <p>Try adjusting your filters or search criteria</p>
            <button class="btn btn--primary" @click="clearFilters">
              Clear Filters
            </button>
          </div>

          <div v-else class="products-grid">
            <ProductCard 
              v-for="product in paginatedProducts" 
              :key="product.id"
              :product="product"
            />
          </div>

          <!-- Pagination -->
          <div v-if="totalPages > 1" class="pagination">
            <button 
              class="page-btn"
              :disabled="currentPage === 1"
              @click="currentPage--"
            >
              <span class="material-icons-outlined">chevron_left</span>
            </button>
            
            <button 
              v-for="page in visiblePages" 
              :key="page"
              class="page-btn"
              :class="{ active: page === currentPage }"
              @click="currentPage = page"
            >
              {{ page }}
            </button>

            <button 
              class="page-btn"
              :disabled="currentPage === totalPages"
              @click="currentPage++"
            >
              <span class="material-icons-outlined">chevron_right</span>
            </button>
          </div>
        </main>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import ProductCard, { type Product } from '@/components/ProductCard.vue'
import { catalogService } from '@/services/api'

const route = useRoute()
const loading = ref(true)
const showFilters = ref(false)
const products = ref<Product[]>([])
const currentPage = ref(1)
const itemsPerPage = 12
const sortBy = ref('featured')

const categories = ['Electronics', 'Fashion', 'Home & Living', 'Sports', 'Books', 'Beauty']

const filters = ref({
  categories: [] as string[],
  minPrice: null as number | null,
  maxPrice: null as number | null,
  minRating: null as number | null,
  inStockOnly: false,
  search: ''
})

// Mock products
const mockProducts: Product[] = [
  { id: '1', name: 'Premium Wireless Headphones Pro', price: 299.99, originalPrice: 399.99, image: 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400', category: 'Electronics', rating: 4.8, reviewCount: 256, inStock: true, stock: 50, isNew: true, discount: 25 },
  { id: '2', name: 'Designer Leather Crossbody Bag', price: 189.99, image: 'https://images.unsplash.com/photo-1548036328-c9fa89d128fa?w=400', category: 'Fashion', rating: 4.6, reviewCount: 142, inStock: true, stock: 25 },
  { id: '3', name: 'Smart Fitness Watch Series X', price: 449.99, originalPrice: 549.99, image: 'https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400', category: 'Electronics', rating: 4.9, reviewCount: 389, inStock: true, stock: 100, discount: 18 },
  { id: '4', name: 'Minimalist Home Desk Lamp', price: 79.99, image: 'https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=400', category: 'Home & Living', rating: 4.5, reviewCount: 87, inStock: true, stock: 45, isNew: true },
  { id: '5', name: 'Professional Running Shoes', price: 159.99, image: 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400', category: 'Sports', rating: 4.7, reviewCount: 203, inStock: true, stock: 80 },
  { id: '6', name: 'Organic Face Serum Collection', price: 89.99, image: 'https://images.unsplash.com/photo-1620916566398-39f1143ab7be?w=400', category: 'Beauty', rating: 4.4, reviewCount: 156, inStock: true, stock: 60 },
  { id: '7', name: 'Classic Literature Box Set', price: 49.99, image: 'https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=400', category: 'Books', rating: 4.8, reviewCount: 312, inStock: true, stock: 200 },
  { id: '8', name: 'Wireless Charging Pad Pro', price: 59.99, image: 'https://images.unsplash.com/photo-1586816879360-004f5b0c51e3?w=400', category: 'Electronics', rating: 4.3, reviewCount: 98, inStock: false, stock: 0 },
  { id: '9', name: 'Premium Cotton T-Shirt Set', price: 69.99, image: 'https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400', category: 'Fashion', rating: 4.5, reviewCount: 178, inStock: true, stock: 150 },
  { id: '10', name: 'Smart Home Speaker Hub', price: 199.99, image: 'https://images.unsplash.com/photo-1543512214-318c7553f230?w=400', category: 'Electronics', rating: 4.6, reviewCount: 234, inStock: true, stock: 40 },
  { id: '11', name: 'Yoga Mat Premium Edition', price: 45.99, image: 'https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?w=400', category: 'Sports', rating: 4.7, reviewCount: 89, inStock: true, stock: 120 },
  { id: '12', name: 'Ceramic Plant Pot Set', price: 34.99, image: 'https://images.unsplash.com/photo-1485955900006-10f4d324d411?w=400', category: 'Home & Living', rating: 4.4, reviewCount: 67, inStock: true, stock: 85 },
]

const filteredProducts = computed(() => {
  let result = [...products.value]
  
  // Category filter
  if (filters.value.categories.length > 0) {
    result = result.filter(p => filters.value.categories.includes(p.category))
  }
  
  // Price filter
  if (filters.value.minPrice !== null) {
    result = result.filter(p => p.price >= filters.value.minPrice!)
  }
  if (filters.value.maxPrice !== null) {
    result = result.filter(p => p.price <= filters.value.maxPrice!)
  }
  
  // Rating filter
  if (filters.value.minRating !== null) {
    result = result.filter(p => p.rating >= filters.value.minRating!)
  }
  
  // Stock filter
  if (filters.value.inStockOnly) {
    result = result.filter(p => p.inStock)
  }
  
  // Search filter
  if (filters.value.search) {
    const search = filters.value.search.toLowerCase()
    result = result.filter(p => 
      p.name.toLowerCase().includes(search) ||
      p.category.toLowerCase().includes(search)
    )
  }
  
  // Sorting
  switch (sortBy.value) {
    case 'price-low':
      result.sort((a, b) => a.price - b.price)
      break
    case 'price-high':
      result.sort((a, b) => b.price - a.price)
      break
    case 'rating':
      result.sort((a, b) => b.rating - a.rating)
      break
    case 'newest':
      result.sort((a, b) => (b.isNew ? 1 : 0) - (a.isNew ? 1 : 0))
      break
  }
  
  return result
})

const totalPages = computed(() => Math.ceil(filteredProducts.value.length / itemsPerPage))

const paginatedProducts = computed(() => {
  const start = (currentPage.value - 1) * itemsPerPage
  return filteredProducts.value.slice(start, start + itemsPerPage)
})

const visiblePages = computed(() => {
  const pages: number[] = []
  const total = totalPages.value
  const current = currentPage.value
  
  let start = Math.max(1, current - 2)
  let end = Math.min(total, current + 2)
  
  for (let i = start; i <= end; i++) {
    pages.push(i)
  }
  
  return pages
})

function applyFilters() {
  currentPage.value = 1
}

function clearFilters() {
  filters.value = {
    categories: [],
    minPrice: null,
    maxPrice: null,
    minRating: null,
    inStockOnly: false,
    search: ''
  }
  currentPage.value = 1
}

function sortProducts() {
  currentPage.value = 1
}

watch(() => route.query, (query) => {
  if (query.category) {
    filters.value.categories = [query.category as string]
  }
  if (query.search) {
    filters.value.search = query.search as string
  }
}, { immediate: true })

onMounted(async () => {
  try {
    const response = await catalogService.getProducts({ limit: 100 })
    // Map API response to match Product interface
    if (response.products && response.products.length > 0) {
      products.value = response.products.map((p: any) => ({
        id: String(p.id),
        name: p.name,
        price: p.price,
        originalPrice: p.originalPrice,
        image: p.imageUrl || 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400',
        category: p.category,
        rating: p.rating || 4.5,
        reviewCount: p.reviewCount || Math.floor(Math.random() * 200) + 50,
        inStock: p.stock > 0,
        stock: p.stock,
        isNew: p.isNew,
        discount: p.discount
      }))
    } else {
      products.value = mockProducts
    }
  } catch (error) {
    console.error('Failed to load products:', error)
    products.value = mockProducts
  } finally {
    loading.value = false
  }
})
</script>

<style lang="scss" scoped>
.catalog {
  padding: 40px 0 100px;

  &__header {
    margin-bottom: 40px;

    h1 {
      font-family: 'Poppins', sans-serif;
      font-size: 2.5rem;
      font-weight: 700;
      color: $text-primary;
      margin: 16px 0 8px;
    }

    p {
      color: $text-muted;
      font-size: 1.1rem;
    }
  }

  &__breadcrumb {
    display: flex;
    align-items: center;
    gap: 8px;
    font-size: 0.9rem;
    color: $text-muted;

    a {
      color: $text-secondary;
      &:hover { color: $primary-400; }
    }

    .separator {
      color: $text-muted;
    }
  }

  &__main {
    display: grid;
    grid-template-columns: 280px 1fr;
    gap: 40px;

    @media (max-width: 1024px) {
      grid-template-columns: 1fr;
    }
  }

  &__sidebar {
    @media (max-width: 1024px) {
      position: fixed;
      top: 0;
      left: 0;
      bottom: 0;
      width: 320px;
      background: $surface;
      z-index: 300;
      padding: 24px;
      transform: translateX(-100%);
      transition: transform 0.3s ease;
      overflow-y: auto;

      &.open {
        transform: translateX(0);
      }
    }

    .filter-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 24px;

      h3 {
        font-size: 1.2rem;
        font-weight: 600;
        color: $text-primary;
      }

      .close-filters {
        display: none;
        background: none;
        border: none;
        color: $text-muted;

        @media (max-width: 1024px) {
          display: block;
        }
      }
    }
  }

  &__toolbar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 24px;
    padding-bottom: 24px;
    border-bottom: 1px solid rgba(255, 255, 255, 0.1);

    .filter-toggle {
      display: none;

      @media (max-width: 1024px) {
        display: flex;
      }
    }

    .toolbar-right {
      display: flex;
      align-items: center;
      gap: 24px;
    }

    .results-count {
      color: $text-muted;
      font-size: 0.9rem;
    }

    .sort-select {
      padding: 10px 16px;
      background: $surface-light;
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-radius: $radius-md;
      color: $text-primary;
      font-size: 0.9rem;

      &:focus {
        outline: none;
        border-color: $primary-500;
      }
    }
  }
}

.filter-group {
  margin-bottom: 24px;
  padding-bottom: 24px;
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);

  h4 {
    font-size: 0.95rem;
    font-weight: 600;
    color: $text-primary;
    margin-bottom: 16px;
  }
}

.filter-options {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.filter-checkbox,
.filter-radio {
  display: flex;
  align-items: center;
  gap: 12px;
  cursor: pointer;
  color: $text-secondary;
  font-size: 0.9rem;

  input {
    display: none;
  }

  .checkmark {
    width: 20px;
    height: 20px;
    border: 2px solid rgba(255, 255, 255, 0.2);
    border-radius: 4px;
    position: relative;
    transition: all 0.2s;

    &::after {
      content: '✓';
      position: absolute;
      inset: 0;
      display: flex;
      align-items: center;
      justify-content: center;
      color: white;
      font-size: 12px;
      opacity: 0;
      transform: scale(0);
      transition: all 0.2s;
    }
  }

  input:checked + .checkmark {
    background: $primary-500;
    border-color: $primary-500;

    &::after {
      opacity: 1;
      transform: scale(1);
    }
  }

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

  &:hover {
    color: $text-primary;
  }
}

.price-inputs {
  display: flex;
  align-items: flex-end;
  gap: 12px;

  .input-group {
    flex: 1;

    label {
      font-size: 0.8rem;
      color: $text-muted;
    }

    input {
      width: 100%;
      padding: 10px 12px;
      background: $surface-light;
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-radius: $radius-sm;
      color: $text-primary;
      font-size: 0.9rem;

      &:focus {
        outline: none;
        border-color: $primary-500;
      }
    }
  }

  .separator {
    color: $text-muted;
    padding-bottom: 10px;
  }
}

.clear-filters {
  width: 100%;
  margin-top: 16px;
}

.products-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 24px;

  @media (max-width: 1200px) {
    grid-template-columns: repeat(2, 1fr);
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
  }
}

.skeleton-card {
  background: $surface;
  border-radius: $radius-lg;
  padding: 20px;

  .skeleton--image {
    aspect-ratio: 1;
    margin-bottom: 16px;
  }

  .skeleton--text {
    height: 20px;
    margin-bottom: 12px;
  }

  .skeleton--short {
    width: 60%;
  }
}

.no-products {
  grid-column: 1 / -1;
  text-align: center;
  padding: 80px 20px;

  .material-icons-outlined {
    font-size: 64px;
    color: $text-muted;
    margin-bottom: 16px;
  }

  h3 {
    font-size: 1.4rem;
    color: $text-primary;
    margin-bottom: 8px;
  }

  p {
    color: $text-muted;
    margin-bottom: 24px;
  }
}

.pagination {
  display: flex;
  justify-content: center;
  gap: 8px;
  margin-top: 48px;

  .page-btn {
    min-width: 44px;
    height: 44px;
    display: flex;
    align-items: center;
    justify-content: center;
    background: $surface;
    border: 1px solid rgba(255, 255, 255, 0.1);
    border-radius: $radius-md;
    color: $text-secondary;
    font-weight: 500;
    transition: all 0.2s;

    &:hover:not(:disabled) {
      border-color: $primary-500;
      color: $primary-400;
    }

    &.active {
      background: $gradient-primary;
      border-color: transparent;
      color: white;
    }

    &:disabled {
      opacity: 0.4;
      cursor: not-allowed;
    }
  }
}
</style>
