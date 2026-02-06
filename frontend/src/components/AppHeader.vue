<template>
  <header class="header" :class="{ 'header--scrolled': isScrolled }">
    <div class="header__container">
      <!-- Logo -->
      <RouterLink to="/" class="header__logo">
        <span class="logo-icon">◈</span>
        <span class="logo-text">
          Cloud<span class="logo-accent">Retail</span>
        </span>
      </RouterLink>

      <!-- Desktop Navigation -->
      <nav class="header__nav">
        <RouterLink to="/" class="nav-link">Home</RouterLink>
        <RouterLink to="/catalog" class="nav-link">Catalog</RouterLink>
        <RouterLink v-if="authStore.isAuthenticated" to="/orders" class="nav-link">Orders</RouterLink>
        <RouterLink v-if="authStore.isAdmin" to="/admin" class="nav-link nav-link--admin">Admin</RouterLink>
      </nav>

      <!-- Actions -->
      <div class="header__actions">
        <!-- Search -->
        <button class="action-btn" @click="toggleSearch">
          <span class="material-icons-outlined">search</span>
        </button>

        <!-- Cart -->
        <RouterLink to="/cart" class="action-btn cart-btn">
          <span class="material-icons-outlined">shopping_bag</span>
          <span v-if="cartStore.totalItems > 0" class="cart-badge">
            {{ cartStore.totalItems }}
          </span>
        </RouterLink>

        <!-- User Menu -->
        <div v-if="authStore.isAuthenticated" class="user-menu">
          <button class="user-btn" @click="toggleUserMenu">
            <div class="user-avatar">
              {{ authStore.user?.firstName?.charAt(0) }}{{ authStore.user?.lastName?.charAt(0) }}
            </div>
          </button>
          <Transition name="dropdown">
            <div v-if="showUserMenu" class="user-dropdown">
              <div class="user-info">
                <p class="user-name">{{ authStore.fullName }}</p>
                <p class="user-email">{{ authStore.user?.email }}</p>
              </div>
              <div class="dropdown-divider"></div>
              <RouterLink to="/account" class="dropdown-item" @click="showUserMenu = false">
                <span class="material-icons-outlined">person</span>
                My Account
              </RouterLink>
              <RouterLink to="/orders" class="dropdown-item" @click="showUserMenu = false">
                <span class="material-icons-outlined">receipt_long</span>
                Orders
              </RouterLink>
              <div class="dropdown-divider"></div>
              <button class="dropdown-item dropdown-item--danger" @click="handleLogout">
                <span class="material-icons-outlined">logout</span>
                Sign Out
              </button>
            </div>
          </Transition>
        </div>

        <template v-else>
          <RouterLink to="/login" class="btn btn--ghost btn--sm">Sign In</RouterLink>
          <RouterLink to="/register" class="btn btn--primary btn--sm">Get Started</RouterLink>
        </template>

        <!-- Mobile Menu Toggle -->
        <button class="mobile-toggle" @click="$emit('toggle-menu')">
          <span class="material-icons-outlined">menu</span>
        </button>
      </div>
    </div>

    <!-- Search Overlay -->
    <Transition name="fade">
      <div v-if="showSearch" class="search-overlay" @click.self="showSearch = false">
        <div class="search-container">
          <span class="material-icons-outlined search-icon">search</span>
          <input 
            ref="searchInput"
            v-model="searchQuery"
            type="text"
            placeholder="Search products..."
            @keyup.enter="handleSearch"
            @keyup.esc="showSearch = false"
          >
          <button class="search-close" @click="showSearch = false">
            <span class="material-icons-outlined">close</span>
          </button>
        </div>
      </div>
    </Transition>
  </header>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted, nextTick } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useCartStore } from '@/stores/cart'

defineEmits(['toggle-menu'])

const router = useRouter()
const authStore = useAuthStore()
const cartStore = useCartStore()

const isScrolled = ref(false)
const showSearch = ref(false)
const showUserMenu = ref(false)
const searchQuery = ref('')
const searchInput = ref<HTMLInputElement | null>(null)

function handleScroll() {
  isScrolled.value = window.scrollY > 20
}

function toggleSearch() {
  showSearch.value = !showSearch.value
  if (showSearch.value) {
    nextTick(() => searchInput.value?.focus())
  }
}

function toggleUserMenu() {
  showUserMenu.value = !showUserMenu.value
}

function handleSearch() {
  if (searchQuery.value.trim()) {
    router.push({ name: 'Catalog', query: { search: searchQuery.value } })
    showSearch.value = false
    searchQuery.value = ''
  }
}

function handleLogout() {
  authStore.logout()
  showUserMenu.value = false
  router.push('/')
}

function handleClickOutside(e: MouseEvent) {
  const target = e.target as HTMLElement
  if (!target.closest('.user-menu')) {
    showUserMenu.value = false
  }
}

onMounted(() => {
  window.addEventListener('scroll', handleScroll)
  document.addEventListener('click', handleClickOutside)
  cartStore.initializeCart()
})

onUnmounted(() => {
  window.removeEventListener('scroll', handleScroll)
  document.removeEventListener('click', handleClickOutside)
})
</script>

<style lang="scss" scoped>
.header {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 200;
  padding: 16px 0;
  background: transparent;
  transition: all 0.3s ease;

  &--scrolled {
    background: rgba(21, 19, 33, 0.95);
    backdrop-filter: blur(20px);
    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.3);
    padding: 12px 0;
  }

  &__container {
    max-width: 1400px;
    margin: 0 auto;
    padding: 0 24px;
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  &__logo {
    display: flex;
    align-items: center;
    gap: 10px;
    text-decoration: none;

    .logo-icon {
      font-size: 2rem;
      color: $primary-400;
    }

    .logo-text {
      font-family: 'Poppins', sans-serif;
      font-size: 1.4rem;
      font-weight: 700;
      color: $text-primary;

      .logo-accent {
        background: linear-gradient(135deg, $primary-400, $secondary-400);
        -webkit-background-clip: text;
        -webkit-text-fill-color: transparent;
      }
    }
  }

  &__nav {
    display: flex;
    gap: 32px;

    @media (max-width: 900px) {
      display: none;
    }

    .nav-link {
      color: $text-secondary;
      font-weight: 500;
      font-size: 0.95rem;
      transition: color 0.2s;

      &:hover,
      &.router-link-active {
        color: $primary-400;
      }

      &--admin {
        color: $secondary-400;
      }
    }
  }

  &__actions {
    display: flex;
    align-items: center;
    gap: 12px;
  }
}

.action-btn {
  width: 44px;
  height: 44px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: rgba(255, 255, 255, 0.05);
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-radius: 50%;
  color: $text-secondary;
  transition: all 0.2s;

  &:hover {
    background: rgba(168, 85, 247, 0.2);
    border-color: $primary-500;
    color: $primary-400;
  }

  .material-icons-outlined {
    font-size: 20px;
  }
}

.cart-btn {
  position: relative;

  .cart-badge {
    position: absolute;
    top: -4px;
    right: -4px;
    min-width: 20px;
    height: 20px;
    padding: 0 6px;
    display: flex;
    align-items: center;
    justify-content: center;
    background: $gradient-primary;
    border-radius: 10px;
    font-size: 0.7rem;
    font-weight: 700;
    color: white;
  }
}

.user-menu {
  position: relative;
}

.user-btn {
  background: none;
  border: none;
  padding: 0;
}

.user-avatar {
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: $gradient-primary;
  border-radius: 50%;
  font-size: 0.85rem;
  font-weight: 600;
  color: white;
  cursor: pointer;
  transition: transform 0.2s;

  &:hover {
    transform: scale(1.05);
  }
}

.user-dropdown {
  position: absolute;
  top: calc(100% + 12px);
  right: 0;
  min-width: 240px;
  background: $surface;
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-radius: $radius-lg;
  box-shadow: $shadow-lg;
  overflow: hidden;

  .user-info {
    padding: 16px;
    background: rgba(168, 85, 247, 0.1);

    .user-name {
      font-weight: 600;
      color: $text-primary;
    }

    .user-email {
      font-size: 0.85rem;
      color: $text-muted;
    }
  }

  .dropdown-divider {
    height: 1px;
    background: rgba(255, 255, 255, 0.1);
  }

  .dropdown-item {
    display: flex;
    align-items: center;
    gap: 12px;
    padding: 12px 16px;
    color: $text-secondary;
    font-size: 0.9rem;
    transition: all 0.2s;
    border: none;
    background: none;
    width: 100%;
    text-align: left;
    cursor: pointer;

    .material-icons-outlined {
      font-size: 18px;
    }

    &:hover {
      background: rgba(255, 255, 255, 0.05);
      color: $text-primary;
    }

    &--danger:hover {
      background: rgba(239, 68, 68, 0.1);
      color: $error;
    }
  }
}

.btn--sm {
  padding: 8px 16px;
  font-size: 0.85rem;
}

.mobile-toggle {
  display: none;
  width: 44px;
  height: 44px;
  align-items: center;
  justify-content: center;
  background: none;
  border: none;
  color: $text-primary;

  @media (max-width: 900px) {
    display: flex;
  }
}

// Search Overlay
.search-overlay {
  position: fixed;
  inset: 0;
  z-index: 300;
  background: rgba(15, 13, 23, 0.95);
  display: flex;
  align-items: flex-start;
  justify-content: center;
  padding-top: 120px;
}

.search-container {
  width: 100%;
  max-width: 600px;
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 16px 24px;
  background: $surface;
  border: 2px solid $primary-500;
  border-radius: $radius-xl;
  box-shadow: $shadow-glow;

  .search-icon {
    color: $primary-400;
    font-size: 24px;
  }

  input {
    flex: 1;
    background: none;
    border: none;
    outline: none;
    font-size: 1.2rem;
    color: $text-primary;

    &::placeholder {
      color: $text-muted;
    }
  }

  .search-close {
    background: none;
    border: none;
    color: $text-muted;
    cursor: pointer;

    &:hover {
      color: $text-primary;
    }
  }
}

// Transitions
.dropdown-enter-active,
.dropdown-leave-active {
  transition: all 0.2s ease;
}

.dropdown-enter-from,
.dropdown-leave-to {
  opacity: 0;
  transform: translateY(-8px);
}

.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.2s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>
