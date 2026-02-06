<template>
  <div class="not-found">
    <div class="not-found__content">
      <div class="not-found__visual">
        <div class="orb orb--1"></div>
        <div class="orb orb--2"></div>
        <span class="error-code">404</span>
      </div>
      
      <h1>Page Not Found</h1>
      <p>The page you're looking for doesn't exist or has been moved.</p>
      
      <div class="not-found__actions">
        <RouterLink to="/" class="btn btn--primary">
          <span class="material-icons-outlined">home</span>
          Go Home
        </RouterLink>
        <button class="btn btn--outline" @click="$router.back()">
          <span class="material-icons-outlined">arrow_back</span>
          Go Back
        </button>
      </div>

      <div class="not-found__search">
        <p>Or try searching:</p>
        <div class="search-box">
          <span class="material-icons-outlined">search</span>
          <input 
            type="text" 
            v-model="searchQuery"
            placeholder="Search for products..."
            @keyup.enter="handleSearch"
          >
          <button @click="handleSearch">Search</button>
        </div>
      </div>

      <div class="not-found__suggestions">
        <h3>Popular Categories</h3>
        <div class="suggestions-grid">
          <RouterLink to="/catalog?category=electronics" class="suggestion-card">
            <span class="material-icons-outlined">devices</span>
            <span>Electronics</span>
          </RouterLink>
          <RouterLink to="/catalog?category=clothing" class="suggestion-card">
            <span class="material-icons-outlined">checkroom</span>
            <span>Clothing</span>
          </RouterLink>
          <RouterLink to="/catalog?category=home" class="suggestion-card">
            <span class="material-icons-outlined">chair</span>
            <span>Home</span>
          </RouterLink>
          <RouterLink to="/catalog?category=sports" class="suggestion-card">
            <span class="material-icons-outlined">fitness_center</span>
            <span>Sports</span>
          </RouterLink>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const searchQuery = ref('')

function handleSearch() {
  if (searchQuery.value.trim()) {
    router.push(`/catalog?search=${encodeURIComponent(searchQuery.value)}`)
  }
}
</script>

<style lang="scss" scoped>
.not-found {
  min-height: calc(100vh - 200px);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 60px 20px;

  &__content {
    text-align: center;
    max-width: 600px;
  }

  &__visual {
    position: relative;
    margin-bottom: 40px;

    .orb {
      position: absolute;
      border-radius: 50%;
      filter: blur(60px);

      &--1 {
        width: 200px;
        height: 200px;
        background: rgba(168, 85, 247, 0.3);
        top: 50%;
        left: 50%;
        transform: translate(-50%, -50%);
      }

      &--2 {
        width: 150px;
        height: 150px;
        background: rgba(20, 184, 166, 0.2);
        top: 60%;
        left: 60%;
        transform: translate(-50%, -50%);
      }
    }

    .error-code {
      position: relative;
      font-family: 'Poppins', sans-serif;
      font-size: 8rem;
      font-weight: 800;
      background: linear-gradient(135deg, $primary-400, $secondary-400);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
      line-height: 1;

      @media (max-width: 480px) {
        font-size: 5rem;
      }
    }
  }

  h1 {
    font-family: 'Poppins', sans-serif;
    font-size: 2rem;
    font-weight: 700;
    color: $text-primary;
    margin-bottom: 16px;
  }

  p {
    color: $text-secondary;
    font-size: 1.1rem;
    margin-bottom: 32px;
  }

  &__actions {
    display: flex;
    gap: 16px;
    justify-content: center;
    margin-bottom: 48px;

    .btn {
      display: inline-flex;
      align-items: center;
      gap: 8px;
    }
  }

  &__search {
    margin-bottom: 48px;

    p {
      color: $text-muted;
      font-size: 0.9rem;
      margin-bottom: 16px;
    }

    .search-box {
      display: flex;
      align-items: center;
      gap: 12px;
      background: $surface-light;
      border-radius: $radius-lg;
      padding: 8px 8px 8px 16px;
      max-width: 400px;
      margin: 0 auto;

      .material-icons-outlined {
        color: $text-muted;
      }

      input {
        flex: 1;
        background: none;
        border: none;
        color: $text-primary;
        font-size: 1rem;

        &::placeholder {
          color: $text-muted;
        }

        &:focus {
          outline: none;
        }
      }

      button {
        padding: 10px 20px;
        background: $primary-500;
        border: none;
        border-radius: $radius-md;
        color: white;
        font-weight: 500;
        cursor: pointer;
        transition: background 0.2s;

        &:hover {
          background: $primary-600;
        }
      }
    }
  }

  &__suggestions {
    h3 {
      color: $text-secondary;
      font-size: 1rem;
      font-weight: 500;
      margin-bottom: 20px;
    }

    .suggestions-grid {
      display: grid;
      grid-template-columns: repeat(4, 1fr);
      gap: 16px;

      @media (max-width: 600px) {
        grid-template-columns: repeat(2, 1fr);
      }
    }

    .suggestion-card {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 10px;
      padding: 20px;
      background: $surface-light;
      border-radius: $radius-lg;
      transition: all 0.2s;

      .material-icons-outlined {
        font-size: 28px;
        color: $primary-400;
      }

      span:last-child {
        color: $text-secondary;
        font-size: 0.9rem;
      }

      &:hover {
        background: rgba(168, 85, 247, 0.1);
        transform: translateY(-2px);

        .material-icons-outlined {
          color: $primary-300;
        }

        span:last-child {
          color: $text-primary;
        }
      }
    }
  }
}
</style>
