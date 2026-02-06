<template>
  <div class="account">
    <div class="container">
      <div class="account__grid">
        <!-- Sidebar -->
        <aside class="account__sidebar">
          <div class="user-card">
            <div class="user-avatar">
              {{ authStore.user?.firstName?.[0] }}{{ authStore.user?.lastName?.[0] }}
            </div>
            <div class="user-info">
              <h3>{{ authStore.user?.firstName }} {{ authStore.user?.lastName }}</h3>
              <p>{{ authStore.user?.email }}</p>
            </div>
          </div>

          <nav class="account-nav">
            <button 
              v-for="tab in tabs" 
              :key="tab.id"
              class="nav-item"
              :class="{ active: activeTab === tab.id }"
              @click="activeTab = tab.id"
            >
              <span class="material-icons-outlined">{{ tab.icon }}</span>
              {{ tab.label }}
            </button>
          </nav>

          <button class="logout-btn" @click="handleLogout">
            <span class="material-icons-outlined">logout</span>
            Sign Out
          </button>
        </aside>

        <!-- Content -->
        <main class="account__content">
          <!-- Profile Tab -->
          <div v-if="activeTab === 'profile'" class="account-section">
            <h2>Profile Settings</h2>
            <form @submit.prevent="saveProfile" class="profile-form">
              <div class="form-row">
                <div class="input-group">
                  <label for="firstName">First Name</label>
                  <input id="firstName" v-model="profile.firstName" type="text" required>
                </div>
                <div class="input-group">
                  <label for="lastName">Last Name</label>
                  <input id="lastName" v-model="profile.lastName" type="text" required>
                </div>
              </div>

              <div class="input-group">
                <label for="email">Email Address</label>
                <input id="email" v-model="profile.email" type="email" required>
              </div>

              <div class="input-group">
                <label for="phone">Phone Number</label>
                <input id="phone" v-model="profile.phone" type="tel">
              </div>

              <button type="submit" class="btn btn--primary" :disabled="saving">
                <span v-if="saving" class="loading-spinner"></span>
                <span v-else>Save Changes</span>
              </button>
            </form>
          </div>

          <!-- Security Tab -->
          <div v-if="activeTab === 'security'" class="account-section">
            <h2>Security Settings</h2>
            
            <div class="security-card">
              <h3>Change Password</h3>
              <form @submit.prevent="changePassword" class="password-form">
                <div class="input-group">
                  <label for="currentPassword">Current Password</label>
                  <input id="currentPassword" v-model="passwords.current" type="password" required>
                </div>
                <div class="input-group">
                  <label for="newPassword">New Password</label>
                  <input id="newPassword" v-model="passwords.new" type="password" required>
                </div>
                <div class="input-group">
                  <label for="confirmPassword">Confirm New Password</label>
                  <input id="confirmPassword" v-model="passwords.confirm" type="password" required>
                </div>
                <button type="submit" class="btn btn--primary">
                  Update Password
                </button>
              </form>
            </div>

            <div class="security-card">
              <h3>Two-Factor Authentication</h3>
              <p>Add an extra layer of security to your account.</p>
              <button class="btn btn--outline">
                <span class="material-icons-outlined">security</span>
                Enable 2FA
              </button>
            </div>
          </div>

          <!-- Addresses Tab -->
          <div v-if="activeTab === 'addresses'" class="account-section">
            <div class="section-header">
              <h2>Saved Addresses</h2>
              <button class="btn btn--primary btn--sm" @click="showAddressModal = true">
                <span class="material-icons-outlined">add</span>
                Add Address
              </button>
            </div>

            <div class="addresses-grid">
              <div 
                v-for="address in addresses" 
                :key="address.id"
                class="address-card"
                :class="{ default: address.isDefault }"
              >
                <div v-if="address.isDefault" class="default-badge">Default</div>
                <div class="address-type">{{ address.type }}</div>
                <p class="address-name">{{ address.name }}</p>
                <p>{{ address.street }}</p>
                <p v-if="address.apartment">{{ address.apartment }}</p>
                <p>{{ address.city }}, {{ address.state }} {{ address.zip }}</p>
                <p>{{ address.phone }}</p>
                <div class="address-actions">
                  <button class="edit-btn">Edit</button>
                  <button class="delete-btn">Delete</button>
                </div>
              </div>
            </div>
          </div>

          <!-- Payment Methods Tab -->
          <div v-if="activeTab === 'payment'" class="account-section">
            <div class="section-header">
              <h2>Payment Methods</h2>
              <button class="btn btn--primary btn--sm">
                <span class="material-icons-outlined">add</span>
                Add Card
              </button>
            </div>

            <div class="payment-cards">
              <div 
                v-for="card in paymentMethods" 
                :key="card.id"
                class="payment-card"
                :class="{ default: card.isDefault }"
              >
                <div v-if="card.isDefault" class="default-badge">Default</div>
                <div class="card-brand">{{ card.brand }}</div>
                <div class="card-number">•••• •••• •••• {{ card.last4 }}</div>
                <div class="card-expiry">Expires {{ card.expiry }}</div>
                <div class="card-actions">
                  <button class="edit-btn">Edit</button>
                  <button class="delete-btn">Remove</button>
                </div>
              </div>
            </div>
          </div>

          <!-- Notifications Tab -->
          <div v-if="activeTab === 'notifications'" class="account-section">
            <h2>Notification Preferences</h2>

            <div class="notifications-list">
              <div 
                v-for="pref in notifications" 
                :key="pref.id"
                class="notification-item"
              >
                <div class="notification-info">
                  <h4>{{ pref.title }}</h4>
                  <p>{{ pref.description }}</p>
                </div>
                <label class="toggle">
                  <input type="checkbox" v-model="pref.enabled">
                  <span class="toggle-slider"></span>
                </label>
              </div>
            </div>

            <button class="btn btn--primary" @click="saveNotifications">
              Save Preferences
            </button>
          </div>
        </main>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useToastStore } from '@/stores/toast'

const router = useRouter()
const authStore = useAuthStore()
const toast = useToastStore()

const activeTab = ref('profile')
const saving = ref(false)
const showAddressModal = ref(false)

const tabs = [
  { id: 'profile', label: 'Profile', icon: 'person' },
  { id: 'security', label: 'Security', icon: 'lock' },
  { id: 'addresses', label: 'Addresses', icon: 'location_on' },
  { id: 'payment', label: 'Payment', icon: 'credit_card' },
  { id: 'notifications', label: 'Notifications', icon: 'notifications' }
]

const profile = reactive({
  firstName: 'John',
  lastName: 'Doe',
  email: 'john.doe@example.com',
  phone: '+1 (555) 123-4567'
})

const passwords = reactive({
  current: '',
  new: '',
  confirm: ''
})

const addresses = ref([
  {
    id: '1',
    type: 'Home',
    name: 'John Doe',
    street: '123 Main Street',
    apartment: 'Apt 4B',
    city: 'New York',
    state: 'NY',
    zip: '10001',
    phone: '+1 (555) 123-4567',
    isDefault: true
  },
  {
    id: '2',
    type: 'Work',
    name: 'John Doe',
    street: '456 Business Ave',
    apartment: 'Floor 12',
    city: 'New York',
    state: 'NY',
    zip: '10002',
    phone: '+1 (555) 987-6543',
    isDefault: false
  }
])

const paymentMethods = ref([
  {
    id: '1',
    brand: '💳 Visa',
    last4: '4242',
    expiry: '12/25',
    isDefault: true
  },
  {
    id: '2',
    brand: '💳 Mastercard',
    last4: '8888',
    expiry: '06/26',
    isDefault: false
  }
])

const notifications = ref([
  {
    id: 'orders',
    title: 'Order Updates',
    description: 'Get notified about your order status',
    enabled: true
  },
  {
    id: 'promotions',
    title: 'Promotions & Offers',
    description: 'Receive exclusive deals and discounts',
    enabled: true
  },
  {
    id: 'newsletter',
    title: 'Newsletter',
    description: 'Weekly updates on new products',
    enabled: false
  },
  {
    id: 'security',
    title: 'Security Alerts',
    description: 'Important security notifications',
    enabled: true
  }
])

async function saveProfile() {
  saving.value = true
  try {
    await new Promise(resolve => setTimeout(resolve, 1000))
    toast.success('Profile updated successfully!')
  } catch (error) {
    toast.error('Failed to update profile')
  } finally {
    saving.value = false
  }
}

async function changePassword() {
  if (passwords.new !== passwords.confirm) {
    toast.error('Passwords do not match')
    return
  }
  try {
    await new Promise(resolve => setTimeout(resolve, 1000))
    toast.success('Password changed successfully!')
    passwords.current = ''
    passwords.new = ''
    passwords.confirm = ''
  } catch (error) {
    toast.error('Failed to change password')
  }
}

async function saveNotifications() {
  try {
    await new Promise(resolve => setTimeout(resolve, 500))
    toast.success('Notification preferences saved!')
  } catch (error) {
    toast.error('Failed to save preferences')
  }
}

function handleLogout() {
  authStore.logout()
  router.push('/login')
  toast.info('You have been signed out')
}

onMounted(() => {
  if (authStore.user) {
    profile.firstName = authStore.user.firstName || 'John'
    profile.lastName = authStore.user.lastName || 'Doe'
    profile.email = authStore.user.email || ''
  }
})
</script>

<style lang="scss" scoped>
.account {
  padding: 40px 0 80px;

  &__grid {
    display: grid;
    grid-template-columns: 280px 1fr;
    gap: 40px;

    @media (max-width: 1024px) {
      grid-template-columns: 1fr;
    }
  }

  &__sidebar {
    background: $surface-light;
    border-radius: $radius-xl;
    padding: 24px;
    height: fit-content;
    position: sticky;
    top: 100px;

    @media (max-width: 1024px) {
      position: static;
    }
  }

  &__content {
    min-height: 500px;
  }
}

.user-card {
  display: flex;
  align-items: center;
  gap: 16px;
  padding-bottom: 24px;
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
  margin-bottom: 24px;

  .user-avatar {
    width: 56px;
    height: 56px;
    background: $gradient-primary;
    border-radius: 50%;
    display: flex;
    align-items: center;
    justify-content: center;
    color: white;
    font-weight: 600;
    font-size: 1.1rem;
  }

  .user-info {
    h3 {
      color: $text-primary;
      font-weight: 600;
      margin-bottom: 4px;
    }

    p {
      color: $text-muted;
      font-size: 0.85rem;
    }
  }
}

.account-nav {
  display: flex;
  flex-direction: column;
  gap: 4px;
  margin-bottom: 24px;

  .nav-item {
    display: flex;
    align-items: center;
    gap: 12px;
    padding: 12px 16px;
    background: none;
    border: none;
    border-radius: $radius-md;
    color: $text-secondary;
    font-size: 0.95rem;
    cursor: pointer;
    transition: all 0.2s;
    text-align: left;

    .material-icons-outlined {
      font-size: 20px;
    }

    &:hover {
      background: rgba(255, 255, 255, 0.05);
      color: $text-primary;
    }

    &.active {
      background: rgba(168, 85, 247, 0.15);
      color: $primary-400;
    }
  }
}

.logout-btn {
  display: flex;
  align-items: center;
  gap: 12px;
  width: 100%;
  padding: 12px 16px;
  background: none;
  border: 1px solid rgba(239, 68, 68, 0.3);
  border-radius: $radius-md;
  color: $error;
  font-size: 0.95rem;
  cursor: pointer;
  transition: all 0.2s;

  &:hover {
    background: rgba(239, 68, 68, 0.1);
  }
}

.account-section {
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

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 28px;

  h2 {
    margin-bottom: 0;
  }

  .btn {
    display: inline-flex;
    gap: 6px;
  }
}

.form-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px;

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
  }
}

.input-group {
  margin-bottom: 20px;
}

.profile-form,
.password-form {
  max-width: 500px;

  .btn {
    margin-top: 8px;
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

.security-card {
  background: $dark-200;
  border-radius: $radius-lg;
  padding: 24px;
  margin-bottom: 20px;

  h3 {
    color: $text-primary;
    font-size: 1.1rem;
    font-weight: 600;
    margin-bottom: 16px;
  }

  p {
    color: $text-muted;
    margin-bottom: 16px;
  }

  .btn {
    display: inline-flex;
    gap: 8px;
  }
}

.addresses-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 20px;
}

.address-card {
  position: relative;
  background: $dark-200;
  border-radius: $radius-lg;
  padding: 20px;
  border: 2px solid transparent;

  &.default {
    border-color: $primary-500;
  }

  .default-badge {
    position: absolute;
    top: 12px;
    right: 12px;
    background: rgba(168, 85, 247, 0.2);
    color: $primary-400;
    padding: 4px 10px;
    border-radius: $radius-full;
    font-size: 0.7rem;
    font-weight: 600;
    text-transform: uppercase;
  }

  .address-type {
    color: $text-muted;
    font-size: 0.8rem;
    text-transform: uppercase;
    font-weight: 600;
    margin-bottom: 8px;
  }

  .address-name {
    color: $text-primary;
    font-weight: 500;
    margin-bottom: 8px;
  }

  p {
    color: $text-secondary;
    font-size: 0.9rem;
    line-height: 1.5;
  }

  .address-actions {
    display: flex;
    gap: 12px;
    margin-top: 16px;
    padding-top: 16px;
    border-top: 1px solid rgba(255, 255, 255, 0.05);

    button {
      background: none;
      border: none;
      font-size: 0.9rem;
      cursor: pointer;
    }

    .edit-btn {
      color: $primary-400;

      &:hover {
        color: $primary-300;
      }
    }

    .delete-btn {
      color: $error;

      &:hover {
        color: lighten($error, 10%);
      }
    }
  }
}

.payment-cards {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.payment-card {
  position: relative;
  display: grid;
  grid-template-columns: 1fr auto auto;
  align-items: center;
  gap: 24px;
  background: $dark-200;
  border-radius: $radius-lg;
  padding: 20px 24px;
  border: 2px solid transparent;

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
    gap: 12px;
  }

  &.default {
    border-color: $primary-500;
  }

  .default-badge {
    position: absolute;
    top: 12px;
    right: 12px;
    background: rgba(168, 85, 247, 0.2);
    color: $primary-400;
    padding: 4px 10px;
    border-radius: $radius-full;
    font-size: 0.7rem;
    font-weight: 600;
    text-transform: uppercase;

    @media (max-width: 600px) {
      position: static;
      width: fit-content;
    }
  }

  .card-brand {
    font-size: 1.2rem;
  }

  .card-number {
    color: $text-primary;
    font-weight: 500;
    font-family: monospace;
    letter-spacing: 1px;
  }

  .card-expiry {
    color: $text-muted;
    font-size: 0.9rem;
  }

  .card-actions {
    display: flex;
    gap: 12px;

    button {
      background: none;
      border: none;
      font-size: 0.9rem;
      cursor: pointer;
    }

    .edit-btn {
      color: $primary-400;

      &:hover {
        color: $primary-300;
      }
    }

    .delete-btn {
      color: $error;

      &:hover {
        color: lighten($error, 10%);
      }
    }
  }
}

.notifications-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
  margin-bottom: 28px;
}

.notification-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px;
  background: $dark-200;
  border-radius: $radius-lg;

  .notification-info {
    h4 {
      color: $text-primary;
      font-weight: 500;
      margin-bottom: 4px;
    }

    p {
      color: $text-muted;
      font-size: 0.85rem;
    }
  }
}

.toggle {
  position: relative;
  width: 48px;
  height: 28px;
  cursor: pointer;

  input {
    opacity: 0;
    width: 0;
    height: 0;
  }

  .toggle-slider {
    position: absolute;
    inset: 0;
    background: rgba(255, 255, 255, 0.1);
    border-radius: 28px;
    transition: all 0.2s;

    &::before {
      content: '';
      position: absolute;
      width: 20px;
      height: 20px;
      left: 4px;
      top: 4px;
      background: white;
      border-radius: 50%;
      transition: all 0.2s;
    }
  }

  input:checked + .toggle-slider {
    background: $primary-500;

    &::before {
      transform: translateX(20px);
    }
  }
}
</style>
