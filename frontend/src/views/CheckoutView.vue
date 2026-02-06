<template>
  <div class="checkout">
    <div class="container">
      <div class="checkout__header">
        <RouterLink to="/" class="checkout__logo">
          <span class="logo-icon">◈</span>
          <span class="logo-text">CloudRetail</span>
        </RouterLink>
        <div class="checkout__steps">
          <div 
            v-for="(step, idx) in steps" 
            :key="step.id"
            class="step"
            :class="{ 
              active: currentStep === step.id, 
              completed: idx < steps.findIndex(s => s.id === currentStep)
            }"
          >
            <div class="step__number">
              <span v-if="idx < steps.findIndex(s => s.id === currentStep)" class="material-icons-outlined">check</span>
              <span v-else>{{ idx + 1 }}</span>
            </div>
            <span class="step__label">{{ step.label }}</span>
          </div>
        </div>
      </div>

      <div class="checkout__content">
        <div class="checkout__main">
          <!-- Shipping Step -->
          <div v-if="currentStep === 'shipping'" class="checkout__section">
            <h2>Shipping Information</h2>
            <form @submit.prevent="goToPayment">
              <div class="form-row">
                <div class="input-group">
                  <label for="firstName">First Name</label>
                  <input id="firstName" v-model="shipping.firstName" type="text" required>
                </div>
                <div class="input-group">
                  <label for="lastName">Last Name</label>
                  <input id="lastName" v-model="shipping.lastName" type="text" required>
                </div>
              </div>

              <div class="input-group">
                <label for="email">Email Address</label>
                <input id="email" v-model="shipping.email" type="email" required>
              </div>

              <div class="input-group">
                <label for="phone">Phone Number</label>
                <input id="phone" v-model="shipping.phone" type="tel" required>
              </div>

              <div class="input-group">
                <label for="address">Street Address</label>
                <input id="address" v-model="shipping.address" type="text" required>
              </div>

              <div class="input-group">
                <label for="address2">Apartment, suite, etc. (optional)</label>
                <input id="address2" v-model="shipping.address2" type="text">
              </div>

              <div class="form-row">
                <div class="input-group">
                  <label for="city">City</label>
                  <input id="city" v-model="shipping.city" type="text" required>
                </div>
                <div class="input-group">
                  <label for="state">State</label>
                  <input id="state" v-model="shipping.state" type="text" placeholder="Enter state" required>
                </div>
                <div class="input-group">
                  <label for="zip">ZIP Code</label>
                  <input id="zip" v-model="shipping.zip" type="text" required>
                </div>
              </div>

              <div class="shipping-methods">
                <h3>Shipping Method</h3>
                <div class="methods">
                  <label 
                    v-for="method in shippingMethods" 
                    :key="method.id"
                    class="method"
                    :class="{ selected: selectedShipping === method.id }"
                  >
                    <input 
                      type="radio" 
                      :value="method.id" 
                      v-model="selectedShipping"
                    >
                    <div class="method__content">
                      <div class="method__info">
                        <span class="method__name">{{ method.name }}</span>
                        <span class="method__time">{{ method.time }}</span>
                      </div>
                      <span class="method__price">
                        {{ method.price === 0 ? 'FREE' : `$${method.price.toFixed(2)}` }}
                      </span>
                    </div>
                  </label>
                </div>
              </div>

              <div class="form-actions">
                <RouterLink to="/cart" class="btn btn--ghost">
                  <span class="material-icons-outlined">arrow_back</span>
                  Back to Cart
                </RouterLink>
                <button type="submit" class="btn btn--primary">
                  Continue to Payment
                  <span class="material-icons-outlined">arrow_forward</span>
                </button>
              </div>
            </form>
          </div>

          <!-- Payment Step -->
          <div v-if="currentStep === 'payment'" class="checkout__section">
            <h2>Payment Information</h2>
            <form @submit.prevent="goToReview">
              <div class="payment-methods">
                <label 
                  v-for="method in paymentMethods" 
                  :key="method.id"
                  class="payment-method"
                  :class="{ selected: selectedPayment === method.id }"
                >
                  <input 
                    type="radio" 
                    :value="method.id" 
                    v-model="selectedPayment"
                  >
                  <span class="method__icon">{{ method.icon }}</span>
                  <span class="method__name">{{ method.name }}</span>
                </label>
              </div>

              <div v-if="selectedPayment === 'card'" class="card-form">
                <div class="input-group">
                  <label for="cardNumber">Card Number</label>
                  <input 
                    id="cardNumber" 
                    v-model="payment.cardNumber" 
                    type="text" 
                    placeholder="1234 5678 9012 3456"
                    maxlength="19"
                    required
                  >
                </div>

                <div class="input-group">
                  <label for="cardName">Name on Card</label>
                  <input 
                    id="cardName" 
                    v-model="payment.cardName" 
                    type="text" 
                    placeholder="John Doe"
                    required
                  >
                </div>

                <div class="form-row">
                  <div class="input-group">
                    <label for="expiry">Expiry Date</label>
                    <input 
                      id="expiry" 
                      v-model="payment.expiry" 
                      type="text" 
                      placeholder="MM/YY"
                      maxlength="5"
                      required
                    >
                  </div>
                  <div class="input-group">
                    <label for="cvv">CVV</label>
                    <input 
                      id="cvv" 
                      v-model="payment.cvv" 
                      type="text" 
                      placeholder="123"
                      maxlength="4"
                      required
                    >
                  </div>
                </div>

                <label class="save-card">
                  <input type="checkbox" v-model="saveCard">
                  <span class="checkmark"></span>
                  Save card for future purchases
                </label>
              </div>

              <div class="form-actions">
                <button type="button" class="btn btn--ghost" @click="currentStep = 'shipping'">
                  <span class="material-icons-outlined">arrow_back</span>
                  Back to Shipping
                </button>
                <button type="submit" class="btn btn--primary">
                  Review Order
                  <span class="material-icons-outlined">arrow_forward</span>
                </button>
              </div>
            </form>
          </div>

          <!-- Review Step -->
          <div v-if="currentStep === 'review'" class="checkout__section">
            <h2>Review Your Order</h2>

            <div class="review-section">
              <div class="review-header">
                <h3>Shipping Details</h3>
                <button @click="currentStep = 'shipping'" class="edit-btn">Edit</button>
              </div>
              <div class="review-content">
                <p>{{ shipping.firstName }} {{ shipping.lastName }}</p>
                <p>{{ shipping.address }}</p>
                <p v-if="shipping.address2">{{ shipping.address2 }}</p>
                <p>{{ shipping.city }}, {{ shipping.state }} {{ shipping.zip }}</p>
                <p>{{ shipping.phone }}</p>
              </div>
            </div>

            <div class="review-section">
              <div class="review-header">
                <h3>Payment Method</h3>
                <button @click="currentStep = 'payment'" class="edit-btn">Edit</button>
              </div>
              <div class="review-content">
                <p v-if="selectedPayment === 'card'">
                  💳 Card ending in {{ payment.cardNumber.slice(-4) }}
                </p>
                <p v-else>{{ paymentMethods.find(m => m.id === selectedPayment)?.name }}</p>
              </div>
            </div>

            <div class="review-section">
              <div class="review-header">
                <h3>Order Items</h3>
                <RouterLink to="/cart" class="edit-btn">Edit</RouterLink>
              </div>
              <div class="review-items">
                <div 
                  v-for="item in cartStore.items" 
                  :key="item.productId"
                  class="review-item"
                >
                  <div class="item-image">
                    <img :src="item.image" :alt="item.name">
                  </div>
                  <div class="item-details">
                    <span class="item-name">{{ item.name }}</span>
                    <span class="item-qty">Qty: {{ item.quantity }}</span>
                  </div>
                  <span class="item-price">${{ (item.price * item.quantity).toFixed(2) }}</span>
                </div>
              </div>
            </div>

            <div class="form-actions">
              <button type="button" class="btn btn--ghost" @click="currentStep = 'payment'">
                <span class="material-icons-outlined">arrow_back</span>
                Back to Payment
              </button>
              <button 
                class="btn btn--primary btn--lg"
                @click="placeOrder"
                :disabled="processing"
              >
                <span v-if="processing" class="loading-spinner"></span>
                <template v-else>
                  <span class="material-icons-outlined">lock</span>
                  Place Order
                </template>
              </button>
            </div>
          </div>

          <!-- Confirmation Step -->
          <div v-if="currentStep === 'confirmation'" class="checkout__section confirmation">
            <div class="success-icon">
              <span class="material-icons-outlined">check_circle</span>
            </div>
            <h2>Order Confirmed!</h2>
            <p class="order-number">Order #{{ orderNumber }}</p>
            <p class="confirmation-text">
              Thank you for your purchase! We've sent a confirmation email to 
              <strong>{{ shipping.email }}</strong>
            </p>
            <div class="confirmation-actions">
              <RouterLink to="/orders" class="btn btn--outline">
                View Order
              </RouterLink>
              <RouterLink to="/catalog" class="btn btn--primary">
                Continue Shopping
              </RouterLink>
            </div>
          </div>
        </div>

        <!-- Order Summary Sidebar -->
        <div class="checkout__sidebar" v-if="currentStep !== 'confirmation'">
          <div class="summary-card">
            <h3>Order Summary</h3>
            
            <div class="summary-items">
              <div 
                v-for="item in cartStore.items" 
                :key="item.productId"
                class="summary-item"
              >
                <div class="item-image">
                  <img :src="item.image" :alt="item.name">
                  <span class="item-qty">{{ item.quantity }}</span>
                </div>
                <div class="item-details">
                  <span class="item-name">{{ item.name }}</span>
                  <span class="item-price">${{ item.price.toFixed(2) }}</span>
                </div>
              </div>
            </div>

            <div class="summary-divider"></div>

            <div class="summary-row">
              <span>Subtotal</span>
              <span>${{ cartStore.subtotal.toFixed(2) }}</span>
            </div>
            <div class="summary-row">
              <span>Shipping</span>
              <span>{{ shippingCost === 0 ? 'FREE' : `$${shippingCost.toFixed(2)}` }}</span>
            </div>
            <div class="summary-row">
              <span>Tax</span>
              <span>${{ tax.toFixed(2) }}</span>
            </div>

            <div class="summary-divider"></div>

            <div class="summary-row total">
              <span>Total</span>
              <span>${{ total.toFixed(2) }}</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useCartStore } from '@/stores/cart'
import { useAuthStore } from '@/stores/auth'
import { useToastStore } from '@/stores/toast'
import { transactionService } from '@/services/api'

const router = useRouter()
const cartStore = useCartStore()
const authStore = useAuthStore()
const toast = useToastStore()

// Check for empty cart on mount
onMounted(() => {
  if (cartStore.items.length === 0) {
    toast.warning('Your cart is empty')
    router.push('/catalog')
    return
  }
  
  // Pre-fill email from authenticated user if logged in
  if (authStore.isAuthenticated && authStore.user?.email) {
    shipping.email = authStore.user.email
  }
})

const currentStep = ref('shipping')
const processing = ref(false)
const orderNumber = ref('')
const saveCard = ref(false)
const selectedShipping = ref('standard')
const selectedPayment = ref('cod')

const steps = [
  { id: 'shipping', label: 'Shipping' },
  { id: 'payment', label: 'Payment' },
  { id: 'review', label: 'Review' },
  { id: 'confirmation', label: 'Confirmation' }
]

const shippingMethods = [
  { id: 'standard', name: 'Standard Shipping', time: '5-7 business days', price: 0 },
  { id: 'express', name: 'Express Shipping', time: '2-3 business days', price: 9.99 },
  { id: 'overnight', name: 'Overnight Shipping', time: '1 business day', price: 19.99 }
]

const paymentMethods = [
  { id: 'cod', name: 'Cash on Delivery', icon: '💵' },
  { id: 'card', name: 'Credit Card', icon: '💳' },
  { id: 'paypal', name: 'PayPal', icon: '🅿️' },
  { id: 'apple', name: 'Apple Pay', icon: '🍎' }
]

const shipping = reactive({
  firstName: '',
  lastName: '',
  email: '',
  phone: '',
  address: '',
  address2: '',
  city: '',
  state: '',
  zip: ''
})

const payment = reactive({
  cardNumber: '',
  cardName: '',
  expiry: '',
  cvv: ''
})

const shippingCost = computed(() => {
  const method = shippingMethods.find(m => m.id === selectedShipping.value)
  return method?.price || 0
})

const tax = computed(() => cartStore.subtotal * 0.08)

const total = computed(() => {
  return cartStore.subtotal + shippingCost.value + tax.value
})

function goToPayment() {
  currentStep.value = 'payment'
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

function goToReview() {
  currentStep.value = 'review'
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

async function placeOrder() {
  processing.value = true

  try {
    // Build the order request matching backend DTO
    const orderRequest = {
      items: cartStore.items.map(item => ({
        productId: String(item.productId),
        productName: item.name,
        productImage: item.image,
        variantId: item.variantId || null,
        variantName: item.variantName || null,
        unitPrice: item.price,
        quantity: item.quantity
      })),
      shippingAddress: {
        fullName: `${shipping.firstName} ${shipping.lastName}`,
        addressLine1: shipping.address,
        addressLine2: shipping.address2 || null,
        city: shipping.city,
        state: shipping.state,
        postalCode: shipping.zip,
        country: 'US',
        phone: shipping.phone
      },
      paymentInfo: {
        paymentMethod: selectedPayment.value,
        cardToken: selectedPayment.value === 'card' ? 'tok_simulated' : null,
        cardLast4: selectedPayment.value === 'card' ? payment.cardNumber.slice(-4) : null,
        cardBrand: selectedPayment.value === 'card' ? 'Visa' : null
      },
      promoCode: null
    }

    const response = await transactionService.createOrder(orderRequest)
    
    orderNumber.value = response.orderNumber || 'CR' + Date.now().toString().slice(-8)
    cartStore.clearCart()
    currentStep.value = 'confirmation'
    toast.success('Order placed successfully!')
  } catch (error: any) {
    console.error('Order placement failed:', error)
    const errorMessage = error.response?.data?.error || error.response?.data?.Error || 'Failed to place order. Please try again.'
    toast.error(errorMessage)
  } finally {
    processing.value = false
  }
}
</script>
<style lang="scss" scoped>
.checkout {
  min-height: 100vh;
  padding: 0;
  background: $dark-100;

  &__header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 20px 40px;
    background: $dark-200;
    border-bottom: 1px solid rgba(255, 255, 255, 0.05);

    @media (max-width: 768px) {
      flex-direction: column;
      gap: 24px;
      padding: 20px;
    }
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

  &__steps {
    display: flex;
    gap: 40px;

    @media (max-width: 768px) {
      gap: 20px;
    }

    .step {
      display: flex;
      align-items: center;
      gap: 10px;

      &__number {
        width: 32px;
        height: 32px;
        border-radius: 50%;
        background: $surface-light;
        color: $text-muted;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 0.85rem;
        font-weight: 600;
        transition: all 0.2s;
      }

      &__label {
        color: $text-muted;
        font-size: 0.9rem;

        @media (max-width: 480px) {
          display: none;
        }
      }

      &.active {
        .step__number {
          background: $primary-500;
          color: white;
        }

        .step__label {
          color: $text-primary;
          font-weight: 500;
        }
      }

      &.completed {
        .step__number {
          background: $success;
          color: white;
        }

        .step__label {
          color: $success;
        }
      }
    }
  }

  &__content {
    display: grid;
    grid-template-columns: 1fr 380px;
    gap: 40px;
    padding: 40px;
    max-width: 1200px;
    margin: 0 auto;

    @media (max-width: 1024px) {
      grid-template-columns: 1fr;
      padding: 24px;
    }
  }

  &__section {
    background: $surface-light;
    border-radius: $radius-xl;
    padding: 32px;

    h2 {
      font-family: 'Poppins', sans-serif;
      font-size: 1.5rem;
      font-weight: 600;
      color: $text-primary;
      margin-bottom: 28px;
    }
  }
}

.form-row {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
  gap: 16px;
}

.input-group {
  margin-bottom: 20px;

  select {
    width: 100%;
    padding: 14px 16px;
    background: $dark-200;
    border: 1px solid rgba(255, 255, 255, 0.1);
    border-radius: $radius-md;
    color: $text-primary;
    font-size: 0.95rem;
    cursor: pointer;

    &:focus {
      outline: none;
      border-color: $primary-500;
    }
  }
}

.shipping-methods,
.payment-methods {
  margin: 28px 0;

  h3 {
    font-size: 1rem;
    font-weight: 600;
    color: $text-primary;
    margin-bottom: 16px;
  }

  .methods {
    display: flex;
    flex-direction: column;
    gap: 12px;
  }
}

.method {
  position: relative;
  cursor: pointer;

  input {
    position: absolute;
    opacity: 0;
  }

  &__content {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 16px 20px;
    background: $dark-200;
    border: 2px solid transparent;
    border-radius: $radius-md;
    transition: all 0.2s;
  }

  &__info {
    display: flex;
    flex-direction: column;
    gap: 4px;
  }

  &__name {
    color: $text-primary;
    font-weight: 500;
  }

  &__time {
    color: $text-muted;
    font-size: 0.85rem;
  }

  &__price {
    color: $text-primary;
    font-weight: 600;
  }

  &.selected .method__content {
    border-color: $primary-500;
    background: rgba(168, 85, 247, 0.1);
  }
}

.payment-methods {
  display: flex;
  gap: 12px;
  flex-wrap: wrap;
  margin-bottom: 24px;

  .payment-method {
    flex: 1;
    min-width: 120px;
    padding: 16px;
    background: $dark-200;
    border: 2px solid transparent;
    border-radius: $radius-md;
    cursor: pointer;
    text-align: center;
    transition: all 0.2s;
    position: relative;

    input {
      position: absolute;
      opacity: 0;
    }

    .method__icon {
      font-size: 1.5rem;
      display: block;
      margin-bottom: 8px;
    }

    .method__name {
      color: $text-secondary;
      font-size: 0.85rem;
    }

    &.selected {
      border-color: $primary-500;
      background: rgba(168, 85, 247, 0.1);

      .method__name {
        color: $text-primary;
      }
    }
  }
}

.card-form {
  background: $dark-200;
  border-radius: $radius-lg;
  padding: 24px;
}

.save-card {
  display: flex;
  align-items: center;
  gap: 12px;
  color: $text-secondary;
  font-size: 0.9rem;
  cursor: pointer;
  margin-top: 8px;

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

.form-actions {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  margin-top: 32px;
  padding-top: 24px;
  border-top: 1px solid rgba(255, 255, 255, 0.1);

  .btn {
    display: inline-flex;
    align-items: center;
    gap: 8px;
  }

  @media (max-width: 480px) {
    flex-direction: column;

    .btn {
      width: 100%;
      justify-content: center;
    }
  }
}

// Review section
.review-section {
  margin-bottom: 24px;
  padding: 20px;
  background: $dark-200;
  border-radius: $radius-lg;

  .review-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 16px;

    h3 {
      font-size: 1rem;
      font-weight: 600;
      color: $text-primary;
    }

    .edit-btn {
      background: none;
      border: none;
      color: $primary-400;
      font-size: 0.9rem;
      cursor: pointer;

      &:hover {
        color: $primary-300;
      }
    }
  }

  .review-content {
    p {
      color: $text-secondary;
      margin-bottom: 4px;
      line-height: 1.5;
    }
  }
}

.review-items {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.review-item {
  display: flex;
  align-items: center;
  gap: 16px;

  .item-image {
    width: 60px;
    height: 60px;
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

    .item-qty {
      color: $text-muted;
      font-size: 0.85rem;
    }
  }

  .item-price {
    color: $text-primary;
    font-weight: 600;
  }
}

// Confirmation
.confirmation {
  text-align: center;
  max-width: 500px;
  margin: 0 auto;

  .success-icon {
    width: 100px;
    height: 100px;
    background: rgba(34, 197, 94, 0.1);
    border-radius: 50%;
    display: flex;
    align-items: center;
    justify-content: center;
    margin: 0 auto 32px;

    .material-icons-outlined {
      font-size: 48px;
      color: $success;
    }
  }

  h2 {
    text-align: center;
    margin-bottom: 12px;
  }

  .order-number {
    color: $primary-400;
    font-weight: 600;
    font-size: 1.1rem;
    margin-bottom: 16px;
  }

  .confirmation-text {
    color: $text-secondary;
    line-height: 1.6;
    margin-bottom: 32px;

    strong {
      color: $text-primary;
    }
  }

  .confirmation-actions {
    display: flex;
    gap: 16px;
    justify-content: center;
  }
}

// Sidebar
.checkout__sidebar {
  @media (max-width: 1024px) {
    order: -1;
  }
}

.summary-card {
  background: $surface-light;
  border-radius: $radius-xl;
  padding: 24px;
  position: sticky;
  top: 20px;

  h3 {
    font-family: 'Poppins', sans-serif;
    font-size: 1.1rem;
    font-weight: 600;
    color: $text-primary;
    margin-bottom: 20px;
  }
}

.summary-items {
  display: flex;
  flex-direction: column;
  gap: 16px;
  max-height: 300px;
  overflow-y: auto;
}

.summary-item {
  display: flex;
  gap: 12px;

  .item-image {
    position: relative;
    width: 56px;
    height: 56px;
    border-radius: $radius-md;
    overflow: hidden;

    img {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }

    .item-qty {
      position: absolute;
      top: -6px;
      right: -6px;
      width: 20px;
      height: 20px;
      background: $primary-500;
      border-radius: 50%;
      color: white;
      font-size: 0.7rem;
      font-weight: 600;
      display: flex;
      align-items: center;
      justify-content: center;
    }
  }

  .item-details {
    flex: 1;
    display: flex;
    flex-direction: column;
    justify-content: center;

    .item-name {
      color: $text-primary;
      font-size: 0.9rem;
      margin-bottom: 4px;
    }

    .item-price {
      color: $text-muted;
      font-size: 0.85rem;
    }
  }
}

.summary-divider {
  height: 1px;
  background: rgba(255, 255, 255, 0.1);
  margin: 20px 0;
}

.summary-row {
  display: flex;
  justify-content: space-between;
  margin-bottom: 12px;
  color: $text-secondary;
  font-size: 0.95rem;

  &.total {
    font-size: 1.15rem;
    font-weight: 600;
    color: $text-primary;
    margin-bottom: 0;
  }
}

.loading-spinner {
  width: 20px;
  height: 20px;
  border: 2px solid rgba(255, 255, 255, 0.3);
  border-top-color: white;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}
</style>


