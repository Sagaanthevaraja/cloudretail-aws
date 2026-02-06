<template>
  <div class="login">
    <div class="login__container">
      <div class="login__visual">
        <div class="login__orb login__orb--1"></div>
        <div class="login__orb login__orb--2"></div>
        <div class="login__content">
          <h2>Welcome Back</h2>
          <p>Sign in to access your account and continue shopping</p>
          <div class="login__features">
            <div class="feature">
              <span class="material-icons-outlined">history</span>
              <span>View Order History</span>
            </div>
            <div class="feature">
              <span class="material-icons-outlined">favorite</span>
              <span>Access Wishlist</span>
            </div>
            <div class="feature">
              <span class="material-icons-outlined">local_offer</span>
              <span>Exclusive Offers</span>
            </div>
          </div>
        </div>
      </div>

      <div class="login__form-section">
        <div class="login__header">
          <RouterLink to="/" class="login__logo">
            <span class="logo-icon">◈</span>
            <span class="logo-text">CloudRetail</span>
          </RouterLink>
        </div>

        <form class="login__form" @submit.prevent="handleSubmit">
          <h1>Sign In</h1>
          <p>Enter your credentials to continue</p>

          <div v-if="error" class="error-alert">
            <span class="material-icons-outlined">error</span>
            {{ error }}
          </div>

          <div class="input-group">
            <label for="email">Email Address</label>
            <input 
              id="email"
              v-model="form.email"
              type="email"
              placeholder="you@example.com"
              required
              autocomplete="email"
            >
          </div>

          <div class="input-group">
            <label for="password">Password</label>
            <div class="password-input">
              <input 
                id="password"
                v-model="form.password"
                :type="showPassword ? 'text' : 'password'"
                placeholder="Enter your password"
                required
                autocomplete="current-password"
              >
              <button 
                type="button"
                class="toggle-password"
                @click="showPassword = !showPassword"
              >
                <span class="material-icons-outlined">
                  {{ showPassword ? 'visibility_off' : 'visibility' }}
                </span>
              </button>
            </div>
          </div>

          <div class="form-options">
            <label class="remember-me">
              <input type="checkbox" v-model="rememberMe">
              <span class="checkmark"></span>
              Remember me
            </label>
            <a href="#" class="forgot-password">Forgot password?</a>
          </div>

          <button 
            type="submit" 
            class="btn btn--primary btn--full"
            :disabled="loading"
          >
            <span v-if="loading" class="loading-spinner"></span>
            <span v-else>Sign In</span>
          </button>

          <div class="divider">
            <span>or continue with</span>
          </div>

          <div class="social-buttons">
            <button type="button" class="social-btn">
              <svg viewBox="0 0 24 24">
                <path fill="currentColor" d="M12.545,10.239v3.821h5.445c-0.712,2.315-2.647,3.972-5.445,3.972c-3.332,0-6.033-2.701-6.033-6.032s2.701-6.032,6.033-6.032c1.498,0,2.866,0.549,3.921,1.453l2.814-2.814C17.503,2.988,15.139,2,12.545,2C7.021,2,2.543,6.477,2.543,12s4.478,10,10.002,10c8.396,0,10.249-7.85,9.426-11.748L12.545,10.239z"/>
              </svg>
              Google
            </button>
            <button type="button" class="social-btn">
              <svg viewBox="0 0 24 24">
                <path fill="currentColor" d="M12 0C5.37 0 0 5.37 0 12c0 5.31 3.435 9.795 8.205 11.385.6.105.825-.255.825-.57 0-.285-.015-1.23-.015-2.235-3.015.555-3.795-.735-4.035-1.41-.135-.345-.72-1.41-1.23-1.695-.42-.225-1.02-.78-.015-.795.945-.015 1.62.87 1.845 1.23 1.08 1.815 2.805 1.305 3.495.99.105-.78.42-1.305.765-1.605-2.67-.3-5.46-1.335-5.46-5.925 0-1.305.465-2.385 1.23-3.225-.12-.3-.54-1.53.12-3.18 0 0 1.005-.315 3.3 1.23.96-.27 1.98-.405 3-.405s2.04.135 3 .405c2.295-1.56 3.3-1.23 3.3-1.23.66 1.65.24 2.88.12 3.18.765.84 1.23 1.905 1.23 3.225 0 4.605-2.805 5.625-5.475 5.925.435.375.81 1.095.81 2.22 0 1.605-.015 2.895-.015 3.3 0 .315.225.69.825.57A12.02 12.02 0 0024 12c0-6.63-5.37-12-12-12z"/>
              </svg>
              GitHub
            </button>
          </div>

          <p class="signup-link">
            Don't have an account? 
            <RouterLink to="/register">Create one</RouterLink>
          </p>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useToastStore } from '@/stores/toast'

const router = useRouter()
const route = useRoute()
const authStore = useAuthStore()
const toast = useToastStore()

const loading = ref(false)
const error = ref('')
const showPassword = ref(false)
const rememberMe = ref(false)

const form = reactive({
  email: '',
  password: ''
})

async function handleSubmit() {
  error.value = ''
  loading.value = true

  try {
    const result = await authStore.login(form.email, form.password)
    
    if (result.success) {
      toast.success('Welcome back!')
      const redirect = route.query.redirect as string || '/'
      router.push(redirect)
    } else {
      error.value = result.error || 'Invalid credentials'
    }
  } catch (err: any) {
    error.value = err.message || 'Login failed. Please try again.'
  } finally {
    loading.value = false
  }
}
</script>

<style lang="scss" scoped>
.login {
  min-height: 100vh;
  display: flex;
  align-items: stretch;
  padding-top: 0 !important;

  &__container {
    display: grid;
    grid-template-columns: 1fr 1fr;
    width: 100%;

    @media (max-width: 1024px) {
      grid-template-columns: 1fr;
    }
  }

  &__visual {
    position: relative;
    display: flex;
    align-items: center;
    justify-content: center;
    background: $gradient-hero;
    padding: 60px;
    overflow: hidden;

    @media (max-width: 1024px) {
      display: none;
    }
  }

  &__orb {
    position: absolute;
    border-radius: 50%;
    filter: blur(80px);

    &--1 {
      width: 400px;
      height: 400px;
      background: rgba(168, 85, 247, 0.4);
      top: -100px;
      right: -100px;
    }

    &--2 {
      width: 300px;
      height: 300px;
      background: rgba(20, 184, 166, 0.3);
      bottom: -50px;
      left: -50px;
    }
  }

  &__content {
    position: relative;
    z-index: 1;
    max-width: 400px;

    h2 {
      font-family: 'Poppins', sans-serif;
      font-size: 2.5rem;
      font-weight: 700;
      color: $text-primary;
      margin-bottom: 16px;
    }

    p {
      color: $text-secondary;
      font-size: 1.1rem;
      margin-bottom: 40px;
    }
  }

  &__features {
    display: flex;
    flex-direction: column;
    gap: 20px;

    .feature {
      display: flex;
      align-items: center;
      gap: 16px;
      color: $text-secondary;

      .material-icons-outlined {
        width: 48px;
        height: 48px;
        display: flex;
        align-items: center;
        justify-content: center;
        background: rgba(168, 85, 247, 0.2);
        border-radius: $radius-md;
        color: $primary-400;
      }
    }
  }

  &__form-section {
    display: flex;
    flex-direction: column;
    justify-content: center;
    padding: 60px;
    background: $dark-200;

    @media (max-width: 480px) {
      padding: 40px 24px;
    }
  }

  &__header {
    margin-bottom: 40px;
  }

  &__logo {
    display: flex;
    align-items: center;
    gap: 10px;
    text-decoration: none;

    .logo-icon {
      font-size: 1.8rem;
      color: $primary-400;
    }

    .logo-text {
      font-family: 'Poppins', sans-serif;
      font-size: 1.3rem;
      font-weight: 700;
      background: linear-gradient(135deg, $primary-400, $secondary-400);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
    }
  }

  &__form {
    max-width: 400px;

    h1 {
      font-family: 'Poppins', sans-serif;
      font-size: 2rem;
      font-weight: 700;
      color: $text-primary;
      margin-bottom: 8px;
    }

    > p {
      color: $text-muted;
      margin-bottom: 32px;
    }
  }
}

.error-alert {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 14px 16px;
  background: rgba(239, 68, 68, 0.1);
  border: 1px solid rgba(239, 68, 68, 0.3);
  border-radius: $radius-md;
  color: $error;
  font-size: 0.9rem;
  margin-bottom: 24px;

  .material-icons-outlined {
    font-size: 20px;
  }
}

.input-group {
  margin-bottom: 20px;
}

.password-input {
  position: relative;

  input {
    padding-right: 48px;
  }

  .toggle-password {
    position: absolute;
    right: 12px;
    top: 50%;
    transform: translateY(-50%);
    background: none;
    border: none;
    color: $text-muted;
    cursor: pointer;

    &:hover {
      color: $text-primary;
    }
  }
}

.form-options {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
}

.remember-me {
  display: flex;
  align-items: center;
  gap: 10px;
  color: $text-secondary;
  font-size: 0.9rem;
  cursor: pointer;

  input {
    display: none;
  }

  .checkmark {
    width: 18px;
    height: 18px;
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
      font-size: 11px;
      opacity: 0;
    }
  }

  input:checked + .checkmark {
    background: $primary-500;
    border-color: $primary-500;

    &::after {
      opacity: 1;
    }
  }
}

.forgot-password {
  color: $primary-400;
  font-size: 0.9rem;

  &:hover {
    color: $primary-300;
  }
}

.btn--full {
  width: 100%;
  padding: 16px;
  font-size: 1rem;

  .loading-spinner {
    width: 20px;
    height: 20px;
    border: 2px solid rgba(255, 255, 255, 0.3);
    border-top-color: white;
    border-radius: 50%;
    animation: spin 0.8s linear infinite;
  }
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

.divider {
  display: flex;
  align-items: center;
  gap: 16px;
  margin: 28px 0;

  &::before,
  &::after {
    content: '';
    flex: 1;
    height: 1px;
    background: rgba(255, 255, 255, 0.1);
  }

  span {
    color: $text-muted;
    font-size: 0.85rem;
  }
}

.social-buttons {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;
}

.social-btn {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  padding: 14px 20px;
  background: $surface-light;
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-radius: $radius-md;
  color: $text-secondary;
  font-size: 0.9rem;
  font-weight: 500;
  transition: all 0.2s;

  svg {
    width: 18px;
    height: 18px;
  }

  &:hover {
    background: rgba(255, 255, 255, 0.1);
    border-color: rgba(255, 255, 255, 0.2);
    color: $text-primary;
  }
}

.signup-link {
  text-align: center;
  margin-top: 32px;
  color: $text-muted;
  font-size: 0.9rem;

  a {
    color: $primary-400;
    font-weight: 500;

    &:hover {
      color: $primary-300;
    }
  }
}
</style>
