<template>
  <div class="home">
    <!-- Hero Section - Different from Project 1 -->
    <section class="hero">
      <div class="hero__bg">
        <div class="hero__orb hero__orb--1"></div>
        <div class="hero__orb hero__orb--2"></div>
        <div class="hero__grid"></div>
      </div>

      <div class="hero__content container">
        <div class="hero__text">
          <span class="hero__badge">
            <span class="pulse"></span>
            Azure Powered Platform
          </span>
          <h1 class="hero__title">
            Enterprise
            <span class="gradient-text">Shopping</span>
            Experience
          </h1>
          <p class="hero__subtitle">
            Discover premium products backed by cloud-native microservices, 
            real-time inventory, and enterprise-grade security.
          </p>
          <div class="hero__actions">
            <RouterLink to="/catalog" class="btn btn--primary btn--lg">
              <span class="material-icons-outlined">storefront</span>
              Browse Catalog
            </RouterLink>
            <RouterLink to="/register" class="btn btn--outline btn--lg">
              <span class="material-icons-outlined">person_add</span>
              Get Started Free
            </RouterLink>
          </div>

          <!-- Stats -->
          <div class="hero__stats">
            <div class="stat">
              <span class="stat__number">50K+</span>
              <span class="stat__label">Products</span>
            </div>
            <div class="stat">
              <span class="stat__number">99.9%</span>
              <span class="stat__label">Uptime</span>
            </div>
            <div class="stat">
              <span class="stat__number">24/7</span>
              <span class="stat__label">Support</span>
            </div>
          </div>
        </div>

        <div class="hero__visual">
          <div class="hero__card hero__card--1">
            <span class="material-icons-outlined">inventory_2</span>
            <span>Real-time Inventory</span>
          </div>
          <div class="hero__card hero__card--2">
            <span class="material-icons-outlined">security</span>
            <span>Enterprise Security</span>
          </div>
          <div class="hero__card hero__card--3">
            <span class="material-icons-outlined">speed</span>
            <span>Lightning Fast</span>
          </div>
          <div class="hero__image">
            <img src="https://images.unsplash.com/photo-1441986300917-64674bd600d8?w=600" alt="Shopping">
          </div>
        </div>
      </div>
    </section>

    <!-- Categories Section -->
    <section class="categories section">
      <div class="container">
        <div class="section-header">
          <h2>Shop by Category</h2>
          <p>Explore our curated collections</p>
        </div>

        <div class="categories__grid">
          <RouterLink 
            v-for="category in categories" 
            :key="category.id"
            :to="`/catalog?category=${category.slug}`"
            class="category-card"
            :style="{ '--accent': category.color }"
          >
            <div class="category-card__icon">
              <span class="material-icons-outlined">{{ category.icon }}</span>
            </div>
            <h3>{{ category.name }}</h3>
            <p>{{ category.count }} products</p>
          </RouterLink>
        </div>
      </div>
    </section>

    <!-- Featured Products -->
    <section class="featured section">
      <div class="container">
        <div class="section-header">
          <h2>Featured Products</h2>
          <RouterLink to="/catalog" class="view-all">
            View All <span class="material-icons-outlined">arrow_forward</span>
          </RouterLink>
        </div>

        <div v-if="loading" class="products-grid">
          <div v-for="i in 4" :key="i" class="skeleton-card">
            <div class="skeleton skeleton--image"></div>
            <div class="skeleton skeleton--text"></div>
            <div class="skeleton skeleton--text skeleton--short"></div>
          </div>
        </div>

        <div v-else class="products-grid">
          <ProductCard 
            v-for="product in featuredProducts" 
            :key="product.id"
            :product="product"
          />
        </div>
      </div>
    </section>

    <!-- Features Section -->
    <section class="features section">
      <div class="container">
        <div class="features__grid">
          <div class="feature-card">
            <div class="feature-card__icon">
              <span class="material-icons-outlined">local_shipping</span>
            </div>
            <h3>Free Express Shipping</h3>
            <p>On orders over $100. Fast, reliable delivery worldwide.</p>
          </div>
          <div class="feature-card">
            <div class="feature-card__icon">
              <span class="material-icons-outlined">verified_user</span>
            </div>
            <h3>Secure Payments</h3>
            <p>256-bit SSL encryption. Your data is always protected.</p>
          </div>
          <div class="feature-card">
            <div class="feature-card__icon">
              <span class="material-icons-outlined">autorenew</span>
            </div>
            <h3>Easy Returns</h3>
            <p>30-day hassle-free return policy. No questions asked.</p>
          </div>
          <div class="feature-card">
            <div class="feature-card__icon">
              <span class="material-icons-outlined">support_agent</span>
            </div>
            <h3>24/7 Support</h3>
            <p>Expert assistance anytime. We're here to help you.</p>
          </div>
        </div>
      </div>
    </section>

    <!-- CTA Section -->
    <section class="cta section">
      <div class="container">
        <div class="cta__content">
          <h2>Ready to Transform Your Shopping Experience?</h2>
          <p>Join thousands of satisfied customers enjoying our enterprise platform.</p>
          <div class="cta__actions">
            <RouterLink to="/register" class="btn btn--secondary btn--lg">
              Create Account
            </RouterLink>
            <RouterLink to="/catalog" class="btn btn--ghost btn--lg">
              Browse Products
            </RouterLink>
          </div>
        </div>
      </div>
    </section>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import ProductCard from '@/components/ProductCard.vue'
import { catalogService } from '@/services/api'

const loading = ref(true)
const featuredProducts = ref<any[]>([])

const categories = [
  { id: 1, name: 'Electronics', slug: 'electronics', icon: 'devices', count: 1240, color: '#a855f7' },
  { id: 2, name: 'Fashion', slug: 'fashion', icon: 'checkroom', count: 2850, color: '#14b8a6' },
  { id: 3, name: 'Home & Living', slug: 'home', icon: 'weekend', count: 1680, color: '#f59e0b' },
  { id: 4, name: 'Sports', slug: 'sports', icon: 'fitness_center', count: 920, color: '#ef4444' },
  { id: 5, name: 'Books', slug: 'books', icon: 'menu_book', count: 3200, color: '#3b82f6' },
  { id: 6, name: 'Beauty', slug: 'beauty', icon: 'spa', count: 1450, color: '#ec4899' }
]

// Mock featured products for demo
const mockProducts = [
  {
    id: '1',
    name: 'Premium Wireless Headphones Pro',
    price: 299.99,
    originalPrice: 399.99,
    image: 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400',
    category: 'Electronics',
    rating: 4.8,
    reviewCount: 256,
    inStock: true,
    stock: 50,
    isNew: true,
    discount: 25
  },
  {
    id: '2',
    name: 'Designer Leather Crossbody Bag',
    price: 189.99,
    image: 'https://images.unsplash.com/photo-1548036328-c9fa89d128fa?w=400',
    category: 'Fashion',
    rating: 4.6,
    reviewCount: 142,
    inStock: true,
    stock: 25
  },
  {
    id: '3',
    name: 'Smart Fitness Watch Series X',
    price: 449.99,
    originalPrice: 549.99,
    image: 'https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400',
    category: 'Electronics',
    rating: 4.9,
    reviewCount: 389,
    inStock: true,
    stock: 100,
    discount: 18
  },
  {
    id: '4',
    name: 'Minimalist Home Desk Lamp',
    price: 79.99,
    image: 'https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=400',
    category: 'Home & Living',
    rating: 4.5,
    reviewCount: 87,
    inStock: true,
    stock: 45,
    isNew: true
  }
]

onMounted(async () => {
  try {
    // Try to fetch from API, fall back to mock
    const response = await catalogService.getFeatured()
    if (response.products && response.products.length > 0) {
      featuredProducts.value = response.products.map((p: any) => ({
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
      featuredProducts.value = mockProducts
    }
  } catch (error) {
    featuredProducts.value = mockProducts
  } finally {
    loading.value = false
  }
})
</script>

<style lang="scss" scoped>
// Hero Section
.hero {
  position: relative;
  min-height: 100vh;
  display: flex;
  align-items: center;
  overflow: hidden;
  padding: 100px 0;

  &__bg {
    position: absolute;
    inset: 0;
    background: $gradient-hero;
    
    .hero__grid {
      position: absolute;
      inset: 0;
      background-image: 
        linear-gradient(rgba(168, 85, 247, 0.03) 1px, transparent 1px),
        linear-gradient(90deg, rgba(168, 85, 247, 0.03) 1px, transparent 1px);
      background-size: 60px 60px;
    }
  }

  &__orb {
    position: absolute;
    border-radius: 50%;
    filter: blur(100px);

    &--1 {
      width: 600px;
      height: 600px;
      background: rgba(168, 85, 247, 0.3);
      top: -200px;
      right: -200px;
      animation: float 20s infinite ease-in-out;
    }

    &--2 {
      width: 400px;
      height: 400px;
      background: rgba(20, 184, 166, 0.25);
      bottom: -100px;
      left: -100px;
      animation: float 15s infinite ease-in-out reverse;
    }
  }

  &__content {
    position: relative;
    z-index: 1;
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 60px;
    align-items: center;

    @media (max-width: 1024px) {
      grid-template-columns: 1fr;
      text-align: center;
    }
  }

  &__badge {
    display: inline-flex;
    align-items: center;
    gap: 8px;
    padding: 8px 16px;
    background: rgba(168, 85, 247, 0.2);
    border: 1px solid rgba(168, 85, 247, 0.3);
    border-radius: $radius-full;
    font-size: 0.85rem;
    font-weight: 500;
    color: $primary-300;
    margin-bottom: 24px;

    .pulse {
      width: 8px;
      height: 8px;
      background: $success;
      border-radius: 50%;
      animation: pulse 2s infinite;
    }
  }

  &__title {
    font-family: 'Poppins', sans-serif;
    font-size: clamp(2.5rem, 5vw, 4rem);
    font-weight: 700;
    line-height: 1.1;
    margin-bottom: 24px;
    color: $text-primary;
  }

  &__subtitle {
    font-size: 1.15rem;
    color: $text-secondary;
    line-height: 1.7;
    margin-bottom: 32px;
    max-width: 500px;

    @media (max-width: 1024px) {
      margin: 0 auto 32px;
    }
  }

  &__actions {
    display: flex;
    gap: 16px;
    margin-bottom: 48px;

    @media (max-width: 1024px) {
      justify-content: center;
    }

    @media (max-width: 480px) {
      flex-direction: column;
    }
  }

  &__stats {
    display: flex;
    gap: 48px;

    @media (max-width: 1024px) {
      justify-content: center;
    }

    .stat {
      &__number {
        display: block;
        font-size: 1.8rem;
        font-weight: 700;
        color: $text-primary;
      }

      &__label {
        font-size: 0.9rem;
        color: $text-muted;
      }
    }
  }

  &__visual {
    position: relative;
    height: 500px;

    @media (max-width: 1024px) {
      display: none;
    }
  }

  &__image {
    position: absolute;
    width: 350px;
    height: 400px;
    right: 50px;
    top: 50%;
    transform: translateY(-50%);
    border-radius: $radius-xl;
    overflow: hidden;
    box-shadow: $shadow-lg, $shadow-glow;
    border: 1px solid rgba(168, 85, 247, 0.3);

    img {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }
  }

  &__card {
    position: absolute;
    display: flex;
    align-items: center;
    gap: 12px;
    padding: 16px 24px;
    background: rgba(30, 27, 46, 0.9);
    backdrop-filter: blur(20px);
    border: 1px solid rgba(255, 255, 255, 0.1);
    border-radius: $radius-lg;
    font-size: 0.9rem;
    font-weight: 500;
    color: $text-primary;
    box-shadow: $shadow-md;

    .material-icons-outlined {
      color: $primary-400;
    }

    &--1 {
      top: 60px;
      left: 0;
      animation: float 8s infinite ease-in-out;
    }

    &--2 {
      top: 200px;
      left: -20px;
      animation: float 10s infinite ease-in-out 1s;
    }

    &--3 {
      bottom: 80px;
      left: 40px;
      animation: float 9s infinite ease-in-out 2s;
    }
  }
}

@keyframes float {
  0%, 100% { transform: translateY(0); }
  50% { transform: translateY(-20px); }
}

@keyframes pulse {
  0%, 100% { opacity: 1; transform: scale(1); }
  50% { opacity: 0.5; transform: scale(1.2); }
}

// Section Styles
.section {
  padding: 100px 0;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 48px;

  h2 {
    font-family: 'Poppins', sans-serif;
    font-size: 2rem;
    font-weight: 700;
    color: $text-primary;
  }

  p {
    color: $text-muted;
    margin-top: 8px;
  }

  .view-all {
    display: flex;
    align-items: center;
    gap: 8px;
    color: $primary-400;
    font-weight: 500;

    &:hover {
      color: $primary-300;
    }
  }

  @media (max-width: 768px) {
    flex-direction: column;
    text-align: center;
    gap: 16px;
  }
}

// Categories
.categories__grid {
  display: grid;
  grid-template-columns: repeat(6, 1fr);
  gap: 20px;

  @media (max-width: 1200px) {
    grid-template-columns: repeat(3, 1fr);
  }

  @media (max-width: 768px) {
    grid-template-columns: repeat(2, 1fr);
  }
}

.category-card {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  padding: 32px 20px;
  background: $surface;
  border: 1px solid rgba(255, 255, 255, 0.08);
  border-radius: $radius-lg;
  transition: all 0.3s ease;

  &:hover {
    transform: translateY(-8px);
    border-color: var(--accent);
    box-shadow: 0 0 30px rgba(168, 85, 247, 0.2);

    .category-card__icon {
      background: var(--accent);
      color: white;
    }
  }

  &__icon {
    width: 64px;
    height: 64px;
    display: flex;
    align-items: center;
    justify-content: center;
    background: rgba(168, 85, 247, 0.1);
    border-radius: $radius-md;
    margin-bottom: 16px;
    color: var(--accent);
    transition: all 0.3s;

    .material-icons-outlined {
      font-size: 28px;
    }
  }

  h3 {
    font-size: 1rem;
    font-weight: 600;
    color: $text-primary;
    margin-bottom: 4px;
  }

  p {
    font-size: 0.85rem;
    color: $text-muted;
  }
}

// Products Grid
.products-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 24px;

  @media (max-width: 1200px) {
    grid-template-columns: repeat(3, 1fr);
  }

  @media (max-width: 900px) {
    grid-template-columns: repeat(2, 1fr);
  }

  @media (max-width: 480px) {
    grid-template-columns: 1fr;
  }
}

// Skeleton Loading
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

// Features
.features__grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 24px;

  @media (max-width: 1024px) {
    grid-template-columns: repeat(2, 1fr);
  }

  @media (max-width: 480px) {
    grid-template-columns: 1fr;
  }
}

.feature-card {
  text-align: center;
  padding: 40px 24px;
  background: $surface;
  border: 1px solid rgba(255, 255, 255, 0.08);
  border-radius: $radius-lg;
  transition: all 0.3s;

  &:hover {
    border-color: rgba(168, 85, 247, 0.3);
    transform: translateY(-4px);

    .feature-card__icon {
      transform: scale(1.1);
    }
  }

  &__icon {
    width: 72px;
    height: 72px;
    display: flex;
    align-items: center;
    justify-content: center;
    background: $gradient-primary;
    border-radius: $radius-lg;
    margin: 0 auto 20px;
    transition: transform 0.3s;

    .material-icons-outlined {
      font-size: 32px;
      color: white;
    }
  }

  h3 {
    font-size: 1.1rem;
    font-weight: 600;
    color: $text-primary;
    margin-bottom: 8px;
  }

  p {
    font-size: 0.9rem;
    color: $text-muted;
    line-height: 1.6;
  }
}

// CTA Section
.cta {
  .container {
    max-width: 800px;
  }

  &__content {
    text-align: center;
    padding: 80px 40px;
    background: $gradient-card;
    border: 1px solid rgba(168, 85, 247, 0.2);
    border-radius: $radius-xl;

    h2 {
      font-family: 'Poppins', sans-serif;
      font-size: 2rem;
      font-weight: 700;
      color: $text-primary;
      margin-bottom: 16px;
    }

    p {
      font-size: 1.1rem;
      color: $text-secondary;
      margin-bottom: 32px;
    }
  }

  &__actions {
    display: flex;
    justify-content: center;
    gap: 16px;

    @media (max-width: 480px) {
      flex-direction: column;
    }
  }
}

.btn--lg {
  padding: 16px 32px;
  font-size: 1rem;
}
</style>
