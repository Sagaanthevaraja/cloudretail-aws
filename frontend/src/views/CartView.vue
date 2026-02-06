<template>
  <div class="cart">
    <div class="container">
      <h1 class="cart__title">Shopping Cart</h1>

      <div v-if="cartStore.items.length === 0" class="cart__empty">
        <div class="empty-icon">
          <span class="material-icons-outlined">shopping_cart</span>
        </div>
        <h2>Your cart is empty</h2>
        <p>Looks like you haven't added anything to your cart yet.</p>
        <RouterLink to="/catalog" class="btn btn--primary">
          <span class="material-icons-outlined">storefront</span>
          Start Shopping
        </RouterLink>
      </div>

      <div v-else class="cart__content">
        <div class="cart__items">
          <div class="cart__header">
            <span class="col-product">Product</span>
            <span class="col-price">Price</span>
            <span class="col-quantity">Quantity</span>
            <span class="col-total">Total</span>
            <span class="col-action"></span>
          </div>

          <TransitionGroup name="cart-item" tag="div" class="cart__list">
            <div 
              v-for="item in cartStore.items" 
              :key="item.productId"
              class="cart__item"
            >
              <div class="item-product">
                <div class="item-image">
                  <img :src="item.image" :alt="item.name">
                </div>
                <div class="item-info">
                  <RouterLink :to="`/product/${item.productId}`" class="item-name">
                    {{ item.name }}
                  </RouterLink>
                  <div class="item-variants" v-if="item.color || item.size">
                    <span v-if="item.color">Color: {{ item.color }}</span>
                    <span v-if="item.size">Size: {{ item.size }}</span>
                  </div>
                </div>
              </div>

              <div class="item-price">
                ${{ item.price.toFixed(2) }}
              </div>

              <div class="item-quantity">
                <div class="quantity-controls">
                  <button 
                    class="qty-btn"
                    @click="updateQuantity(item.productId, item.quantity - 1)"
                    :disabled="item.quantity <= 1"
                  >
                    <span class="material-icons-outlined">remove</span>
                  </button>
                  <span class="qty-value">{{ item.quantity }}</span>
                  <button 
                    class="qty-btn"
                    @click="updateQuantity(item.productId, item.quantity + 1)"
                  >
                    <span class="material-icons-outlined">add</span>
                  </button>
                </div>
              </div>

              <div class="item-total">
                ${{ (item.price * item.quantity).toFixed(2) }}
              </div>

              <div class="item-action">
                <button 
                  class="remove-btn"
                  @click="removeItem(item.productId)"
                >
                  <span class="material-icons-outlined">delete_outline</span>
                </button>
              </div>
            </div>
          </TransitionGroup>

          <div class="cart__actions">
            <RouterLink to="/catalog" class="btn btn--outline">
              <span class="material-icons-outlined">arrow_back</span>
              Continue Shopping
            </RouterLink>
            <button class="btn btn--ghost" @click="clearCart">
              <span class="material-icons-outlined">delete_sweep</span>
              Clear Cart
            </button>
          </div>
        </div>

        <div class="cart__summary">
          <div class="summary-card">
            <h3>Order Summary</h3>

            <div class="summary-row">
              <span>Subtotal ({{ cartStore.itemCount }} items)</span>
              <span>${{ cartStore.subtotal.toFixed(2) }}</span>
            </div>

            <div class="summary-row">
              <span>Shipping</span>
              <span v-if="cartStore.subtotal >= 50" class="free-shipping">FREE</span>
              <span v-else>${{ shipping.toFixed(2) }}</span>
            </div>

            <div class="summary-row">
              <span>Estimated Tax</span>
              <span>${{ tax.toFixed(2) }}</span>
            </div>

            <div class="promo-code">
              <div class="promo-input">
                <input 
                  type="text" 
                  v-model="promoCode"
                  placeholder="Enter promo code"
                  @keyup.enter="applyPromoCode"
                >
                <button 
                  class="btn btn--outline btn--sm"
                  @click="applyPromoCode"
                  :disabled="!promoCode || applyingPromo"
                >
                  Apply
                </button>
              </div>
              <div v-if="promoApplied" class="promo-applied">
                <span class="material-icons-outlined">check_circle</span>
                <span>SAVE10 - 10% off applied!</span>
                <button @click="removePromo">
                  <span class="material-icons-outlined">close</span>
                </button>
              </div>
            </div>

            <div v-if="promoApplied" class="summary-row discount">
              <span>Discount (10%)</span>
              <span>-${{ discount.toFixed(2) }}</span>
            </div>

            <div class="summary-divider"></div>

            <div class="summary-row total">
              <span>Total</span>
              <span>${{ total.toFixed(2) }}</span>
            </div>

            <RouterLink to="/checkout" class="btn btn--primary btn--full checkout-btn">
              <span class="material-icons-outlined">lock</span>
              Proceed to Checkout
            </RouterLink>

            <div class="payment-methods">
              <span>We accept</span>
              <div class="methods">
                <div class="method">💳</div>
                <div class="method">🏦</div>
                <div class="method">📱</div>
              </div>
            </div>

            <div class="security-info">
              <span class="material-icons-outlined">verified_user</span>
              <span>Secure checkout with SSL encryption</span>
            </div>
          </div>

          <!-- Shipping Info -->
          <div class="shipping-info" v-if="cartStore.subtotal < 50">
            <div class="shipping-progress">
              <div 
                class="progress-fill" 
                :style="{ width: `${(cartStore.subtotal / 50) * 100}%` }"
              ></div>
            </div>
            <p>
              Add <strong>${{ (50 - cartStore.subtotal).toFixed(2) }}</strong> more to get 
              <strong>FREE shipping!</strong>
            </p>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useCartStore } from '@/stores/cart'
import { useToastStore } from '@/stores/toast'

const cartStore = useCartStore()
const toast = useToastStore()

const promoCode = ref('')
const promoApplied = ref(false)
const applyingPromo = ref(false)

const shipping = computed(() => cartStore.subtotal >= 50 ? 0 : 9.99)
const tax = computed(() => cartStore.subtotal * 0.08)
const discount = computed(() => promoApplied.value ? cartStore.subtotal * 0.1 : 0)
const total = computed(() => {
  return cartStore.subtotal + shipping.value + tax.value - discount.value
})

function updateQuantity(productId: string, quantity: number) {
  if (quantity < 1) return
  cartStore.updateQuantity(productId, quantity)
}

function removeItem(productId: string) {
  cartStore.removeItem(productId)
  toast.info('Item removed from cart')
}

function clearCart() {
  cartStore.clearCart()
  toast.info('Cart cleared')
}

function applyPromoCode() {
  if (!promoCode.value) return
  
  applyingPromo.value = true
  
  setTimeout(() => {
    if (promoCode.value.toUpperCase() === 'SAVE10') {
      promoApplied.value = true
      toast.success('Promo code applied!')
    } else {
      toast.error('Invalid promo code')
    }
    applyingPromo.value = false
  }, 500)
}

function removePromo() {
  promoApplied.value = false
  promoCode.value = ''
  toast.info('Promo code removed')
}
</script>

<style lang="scss" scoped>
.cart {
  padding: 40px 0 80px;

  &__title {
    font-family: 'Poppins', sans-serif;
    font-size: 2rem;
    font-weight: 700;
    color: $text-primary;
    margin-bottom: 40px;
  }

  &__empty {
    text-align: center;
    padding: 80px 20px;
    max-width: 400px;
    margin: 0 auto;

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

    .btn {
      display: inline-flex;
      gap: 10px;
    }
  }

  &__content {
    display: grid;
    grid-template-columns: 1fr 380px;
    gap: 40px;
    align-items: flex-start;

    @media (max-width: 1024px) {
      grid-template-columns: 1fr;
    }
  }

  &__items {
    background: $surface-light;
    border-radius: $radius-xl;
    padding: 24px;
  }

  &__header {
    display: grid;
    grid-template-columns: 2fr 1fr 1fr 1fr 50px;
    gap: 16px;
    padding-bottom: 16px;
    border-bottom: 1px solid rgba(255, 255, 255, 0.1);
    color: $text-muted;
    font-size: 0.85rem;
    font-weight: 500;

    @media (max-width: 768px) {
      display: none;
    }
  }

  &__item {
    display: grid;
    grid-template-columns: 2fr 1fr 1fr 1fr 50px;
    gap: 16px;
    padding: 24px 0;
    border-bottom: 1px solid rgba(255, 255, 255, 0.05);
    align-items: center;

    @media (max-width: 768px) {
      grid-template-columns: 1fr;
      gap: 16px;
      position: relative;
      padding-right: 40px;

      .item-action {
        position: absolute;
        top: 24px;
        right: 0;
      }
    }

    &:last-child {
      border-bottom: none;
    }
  }

  &__actions {
    display: flex;
    justify-content: space-between;
    margin-top: 24px;
    padding-top: 24px;
    border-top: 1px solid rgba(255, 255, 255, 0.1);

    @media (max-width: 480px) {
      flex-direction: column;
      gap: 12px;
    }

    .btn {
      display: inline-flex;
      gap: 8px;
    }
  }
}

.item-product {
  display: flex;
  gap: 16px;
}

.item-image {
  width: 80px;
  height: 80px;
  border-radius: $radius-md;
  overflow: hidden;
  flex-shrink: 0;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
  }
}

.item-info {
  .item-name {
    display: block;
    color: $text-primary;
    font-weight: 500;
    margin-bottom: 6px;
    transition: color 0.2s;

    &:hover {
      color: $primary-400;
    }
  }

  .item-variants {
    display: flex;
    gap: 16px;
    font-size: 0.85rem;
    color: $text-muted;
  }
}

.item-price {
  color: $text-secondary;
  font-weight: 500;

  @media (max-width: 768px) {
    &::before {
      content: 'Price: ';
      color: $text-muted;
    }
  }
}

.item-quantity {
  .quantity-controls {
    display: inline-flex;
    align-items: center;
    gap: 4px;
    background: $dark-200;
    border-radius: $radius-md;
    padding: 4px;

    .qty-btn {
      width: 32px;
      height: 32px;
      background: transparent;
      border: none;
      border-radius: $radius-sm;
      color: $text-secondary;
      display: flex;
      align-items: center;
      justify-content: center;
      cursor: pointer;
      transition: all 0.2s;

      .material-icons-outlined {
        font-size: 18px;
      }

      &:hover:not(:disabled) {
        background: rgba(255, 255, 255, 0.1);
        color: $text-primary;
      }

      &:disabled {
        opacity: 0.3;
        cursor: not-allowed;
      }
    }

    .qty-value {
      width: 40px;
      text-align: center;
      color: $text-primary;
      font-weight: 500;
    }
  }
}

.item-total {
  color: $text-primary;
  font-weight: 600;
  font-size: 1.05rem;

  @media (max-width: 768px) {
    &::before {
      content: 'Total: ';
      color: $text-muted;
      font-weight: 400;
    }
  }
}

.remove-btn {
  width: 40px;
  height: 40px;
  background: transparent;
  border: none;
  border-radius: $radius-md;
  color: $text-muted;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.2s;

  &:hover {
    background: rgba(239, 68, 68, 0.1);
    color: $error;
  }
}

.cart__summary {
  position: sticky;
  top: 100px;
}

.summary-card {
  background: $surface-light;
  border-radius: $radius-xl;
  padding: 28px;

  h3 {
    font-family: 'Poppins', sans-serif;
    font-size: 1.25rem;
    font-weight: 600;
    color: $text-primary;
    margin-bottom: 24px;
  }
}

.summary-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
  color: $text-secondary;

  .free-shipping {
    color: $success;
    font-weight: 500;
  }

  &.discount {
    color: $success;
  }

  &.total {
    font-size: 1.25rem;
    font-weight: 600;
    color: $text-primary;
    margin-bottom: 0;
  }
}

.summary-divider {
  height: 1px;
  background: rgba(255, 255, 255, 0.1);
  margin: 20px 0;
}

.promo-code {
  margin: 20px 0;
  padding: 16px;
  background: $dark-200;
  border-radius: $radius-md;

  .promo-input {
    display: flex;
    gap: 10px;

    input {
      flex: 1;
      background: $surface-light;
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-radius: $radius-md;
      padding: 10px 14px;
      color: $text-primary;
      font-size: 0.9rem;

      &::placeholder {
        color: $text-muted;
      }

      &:focus {
        outline: none;
        border-color: $primary-500;
      }
    }
  }

  .promo-applied {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-top: 12px;
    color: $success;
    font-size: 0.85rem;

    button {
      margin-left: auto;
      background: none;
      border: none;
      color: $text-muted;
      cursor: pointer;
      padding: 2px;

      &:hover {
        color: $error;
      }

      .material-icons-outlined {
        font-size: 18px;
      }
    }
  }
}

.checkout-btn {
  width: 100%;
  margin-top: 24px;
  padding: 16px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
}

.payment-methods {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 16px;
  margin-top: 20px;
  padding-top: 20px;
  border-top: 1px solid rgba(255, 255, 255, 0.05);

  span {
    color: $text-muted;
    font-size: 0.85rem;
  }

  .methods {
    display: flex;
    gap: 8px;

    .method {
      font-size: 1.5rem;
    }
  }
}

.security-info {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  margin-top: 16px;
  color: $text-muted;
  font-size: 0.8rem;

  .material-icons-outlined {
    font-size: 16px;
    color: $success;
  }
}

.shipping-info {
  margin-top: 20px;
  padding: 20px;
  background: $surface-light;
  border-radius: $radius-lg;
  text-align: center;

  .shipping-progress {
    height: 6px;
    background: rgba(255, 255, 255, 0.1);
    border-radius: 3px;
    margin-bottom: 12px;
    overflow: hidden;

    .progress-fill {
      height: 100%;
      background: $gradient-primary;
      border-radius: 3px;
      transition: width 0.3s;
    }
  }

  p {
    color: $text-secondary;
    font-size: 0.9rem;

    strong {
      color: $secondary-400;
    }
  }
}

// Cart item transition
.cart-item-enter-active,
.cart-item-leave-active {
  transition: all 0.3s ease;
}

.cart-item-enter-from,
.cart-item-leave-to {
  opacity: 0;
  transform: translateX(-20px);
}
</style>
