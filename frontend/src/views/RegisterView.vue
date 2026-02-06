<template>
  <div class="register">
    <div class="register__container">
      <div class="register__form-section">
        <div class="register__header">
          <RouterLink to="/" class="register__logo">
            <span class="logo-icon">◈</span>
            <span class="logo-text">CloudRetail</span>
          </RouterLink>
        </div>

        <form class="register__form" @submit.prevent="handleSubmit">
          <h1>Create Account</h1>
          <p>Join us and start your shopping journey</p>

          <div v-if="error" class="error-alert">
            <span class="material-icons-outlined">error</span>
            {{ error }}
          </div>

          <div class="form-row">
            <div class="input-group">
              <label for="firstName">First Name</label>
              <input 
                id="firstName"
                v-model="form.firstName"
                type="text"
                placeholder="John"
                required
                autocomplete="given-name"
              >
            </div>
            <div class="input-group">
              <label for="lastName">Last Name</label>
              <input 
                id="lastName"
                v-model="form.lastName"
                type="text"
                placeholder="Doe"
                required
                autocomplete="family-name"
              >
            </div>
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
                placeholder="Create a strong password"
                required
                autocomplete="new-password"
                @input="checkPasswordStrength"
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
            <div class="password-strength" v-if="form.password">
              <div class="strength-bar">
                <div 
                  class="strength-fill" 
                  :class="passwordStrength.class"
                  :style="{ width: passwordStrength.percentage + '%' }"
                ></div>
              </div>
              <span :class="passwordStrength.class">{{ passwordStrength.text }}</span>
            </div>
          </div>

          <div class="input-group">
            <label for="confirmPassword">Confirm Password</label>
            <div class="password-input">
              <input 
                id="confirmPassword"
                v-model="form.confirmPassword"
                :type="showConfirmPassword ? 'text' : 'password'"
                placeholder="Confirm your password"
                required
                autocomplete="new-password"
              >
              <button 
                type="button"
                class="toggle-password"
                @click="showConfirmPassword = !showConfirmPassword"
              >
                <span class="material-icons-outlined">
                  {{ showConfirmPassword ? 'visibility_off' : 'visibility' }}
                </span>
              </button>
            </div>
            <span 
              v-if="form.confirmPassword && form.password !== form.confirmPassword" 
              class="error-text"
            >
              Passwords do not match
            </span>
          </div>

          <label class="terms-checkbox">
            <input type="checkbox" v-model="agreeTerms" required>
            <span class="checkmark"></span>
            I agree to the 
            <a href="#">Terms of Service</a> and <a href="#">Privacy Policy</a>
          </label>

          <button 
            type="submit" 
            class="btn btn--primary btn--full"
            :disabled="loading || !isFormValid"
          >
            <span v-if="loading" class="loading-spinner"></span>
            <span v-else>Create Account</span>
          </button>

          <div class="divider">
            <span>or sign up with</span>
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

          <p class="login-link">
            Already have an account? 
            <RouterLink to="/login">Sign in</RouterLink>
          </p>
        </form>
      </div>

      <div class="register__visual">
        <div class="register__orb register__orb--1"></div>
        <div class="register__orb register__orb--2"></div>
        <div class="register__content">
          <h2>Start Shopping Today</h2>
          <p>Create an account to unlock exclusive benefits</p>
          <div class="register__benefits">
            <div class="benefit">
              <div class="benefit__icon">
                <span class="material-icons-outlined">local_shipping</span>
              </div>
              <div class="benefit__content">
                <h4>Free Shipping</h4>
                <p>On orders over $50</p>
              </div>
            </div>
            <div class="benefit">
              <div class="benefit__icon">
                <span class="material-icons-outlined">percent</span>
              </div>
              <div class="benefit__content">
                <h4>Member Discounts</h4>
                <p>Up to 20% off select items</p>
              </div>
            </div>
            <div class="benefit">
              <div class="benefit__icon">
                <span class="material-icons-outlined">support_agent</span>
              </div>
              <div class="benefit__content">
                <h4>Priority Support</h4>
                <p>24/7 customer service</p>
              </div>
            </div>
            <div class="benefit">
              <div class="benefit__icon">
                <span class="material-icons-outlined">card_giftcard</span>
              </div>
              <div class="benefit__content">
                <h4>Rewards Points</h4>
                <p>Earn points on every purchase</p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useToastStore } from '@/stores/toast'

const router = useRouter()
const authStore = useAuthStore()
const toast = useToastStore()

const loading = ref(false)
const error = ref('')
const showPassword = ref(false)
const showConfirmPassword = ref(false)
const agreeTerms = ref(false)

const form = reactive({
  firstName: '',
  lastName: '',
  email: '',
  password: '',
  confirmPassword: ''
})

const passwordStrength = computed(() => {
  const password = form.password
  if (!password) return { percentage: 0, text: '', class: '' }

  let score = 0
  if (password.length >= 8) score++
  if (password.length >= 12) score++
  if (/[A-Z]/.test(password)) score++
  if (/[a-z]/.test(password)) score++
  if (/[0-9]/.test(password)) score++
  if (/[^A-Za-z0-9]/.test(password)) score++

  const levels = [
    { min: 0, max: 1, text: 'Weak', class: 'weak', percentage: 20 },
    { min: 2, max: 2, text: 'Fair', class: 'fair', percentage: 40 },
    { min: 3, max: 3, text: 'Good', class: 'good', percentage: 60 },
    { min: 4, max: 4, text: 'Strong', class: 'strong', percentage: 80 },
    { min: 5, max: 6, text: 'Excellent', class: 'excellent', percentage: 100 }
  ]

  const level = levels.find(l => score >= l.min && score <= l.max) || levels[0]
  return level
})

const isFormValid = computed(() => {
  return (
    form.firstName.trim() &&
    form.lastName.trim() &&
    form.email.trim() &&
    form.password.length >= 8 &&
    form.password === form.confirmPassword &&
    agreeTerms.value
  )
})

function checkPasswordStrength() {
  // Computed property handles this
}

async function handleSubmit() {
  if (!isFormValid.value) return

  error.value = ''
  loading.value = true

  try {
    const result = await authStore.register({
      firstName: form.firstName,
      lastName: form.lastName,
      email: form.email,
      password: form.password
    })

    if (result.success) {
      toast.success('Account created successfully!')
      router.push('/login')
    } else {
      error.value = result.error || 'Registration failed'
    }
  } catch (err: any) {
    error.value = err.message || 'Registration failed. Please try again.'
  } finally {
    loading.value = false
  }
}
</script>

<style lang="scss" scoped>
.register {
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

  &__form-section {
    display: flex;
    flex-direction: column;
    justify-content: center;
    padding: 40px 60px;
    background: $dark-200;
    overflow-y: auto;

    @media (max-width: 480px) {
      padding: 40px 24px;
    }
  }

  &__header {
    margin-bottom: 32px;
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
    max-width: 420px;

    h1 {
      font-family: 'Poppins', sans-serif;
      font-size: 1.8rem;
      font-weight: 700;
      color: $text-primary;
      margin-bottom: 8px;
    }

    > p {
      color: $text-muted;
      margin-bottom: 24px;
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
      bottom: -100px;
      left: -100px;
    }

    &--2 {
      width: 300px;
      height: 300px;
      background: rgba(20, 184, 166, 0.3);
      top: -50px;
      right: -50px;
    }
  }

  &__content {
    position: relative;
    z-index: 1;
    max-width: 400px;

    h2 {
      font-family: 'Poppins', sans-serif;
      font-size: 2.2rem;
      font-weight: 700;
      color: $text-primary;
      margin-bottom: 12px;
    }

    > p {
      color: $text-secondary;
      font-size: 1.05rem;
      margin-bottom: 40px;
    }
  }

  &__benefits {
    display: flex;
    flex-direction: column;
    gap: 20px;

    .benefit {
      display: flex;
      align-items: center;
      gap: 16px;
      padding: 16px;
      background: rgba(255, 255, 255, 0.05);
      border-radius: $radius-lg;
      border: 1px solid rgba(255, 255, 255, 0.08);

      &__icon {
        width: 48px;
        height: 48px;
        display: flex;
        align-items: center;
        justify-content: center;
        background: rgba(168, 85, 247, 0.2);
        border-radius: $radius-md;
        color: $primary-400;
        flex-shrink: 0;
      }

      &__content {
        h4 {
          color: $text-primary;
          font-weight: 600;
          margin-bottom: 2px;
        }

        p {
          color: $text-muted;
          font-size: 0.85rem;
        }
      }
    }
  }
}

.form-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px;

  @media (max-width: 480px) {
    grid-template-columns: 1fr;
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
  margin-bottom: 20px;

  .material-icons-outlined {
    font-size: 20px;
  }
}

.input-group {
  margin-bottom: 16px;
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

.password-strength {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-top: 8px;

  .strength-bar {
    flex: 1;
    height: 4px;
    background: rgba(255, 255, 255, 0.1);
    border-radius: 2px;
    overflow: hidden;
  }

  .strength-fill {
    height: 100%;
    transition: all 0.3s;

    &.weak { background: $error; }
    &.fair { background: #f59e0b; }
    &.good { background: #eab308; }
    &.strong { background: $success; }
    &.excellent { background: $secondary-400; }
  }

  span {
    font-size: 0.75rem;
    font-weight: 500;
    min-width: 60px;

    &.weak { color: $error; }
    &.fair { color: #f59e0b; }
    &.good { color: #eab308; }
    &.strong { color: $success; }
    &.excellent { color: $secondary-400; }
  }
}

.error-text {
  color: $error;
  font-size: 0.8rem;
  margin-top: 6px;
  display: block;
}

.terms-checkbox {
  display: flex;
  align-items: flex-start;
  gap: 12px;
  color: $text-secondary;
  font-size: 0.85rem;
  cursor: pointer;
  margin-bottom: 24px;
  line-height: 1.5;

  input {
    display: none;
  }

  .checkmark {
    width: 18px;
    height: 18px;
    border: 2px solid rgba(255, 255, 255, 0.2);
    border-radius: 4px;
    position: relative;
    flex-shrink: 0;
    margin-top: 2px;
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

  a {
    color: $primary-400;

    &:hover {
      color: $primary-300;
    }
  }
}

.btn--full {
  width: 100%;
  padding: 14px;
  font-size: 1rem;

  &:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }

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
  margin: 24px 0;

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
  padding: 12px 20px;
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

.login-link {
  text-align: center;
  margin-top: 28px;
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
