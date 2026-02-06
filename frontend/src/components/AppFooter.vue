<template>
  <footer class="footer">
    <div class="footer__wave">
      <svg viewBox="0 0 1440 120" preserveAspectRatio="none">
        <path d="M0,60 C240,120 480,0 720,60 C960,120 1200,0 1440,60 L1440,120 L0,120 Z" />
      </svg>
    </div>

    <div class="footer__content">
      <div class="container">
        <div class="footer__grid">
          <!-- Brand -->
          <div class="footer__brand">
            <div class="footer__logo">
              <span class="logo-icon">◈</span>
              <span class="logo-text">CloudRetail</span>
            </div>
            <p class="footer__tagline">
              Enterprise-grade e-commerce platform powered by Azure microservices 
              and modern cloud architecture.
            </p>
            <div class="footer__social">
              <a href="#" class="social-link" aria-label="GitHub">
                <svg viewBox="0 0 24 24" fill="currentColor">
                  <path d="M12 0C5.37 0 0 5.37 0 12c0 5.31 3.435 9.795 8.205 11.385.6.105.825-.255.825-.57 0-.285-.015-1.23-.015-2.235-3.015.555-3.795-.735-4.035-1.41-.135-.345-.72-1.41-1.23-1.695-.42-.225-1.02-.78-.015-.795.945-.015 1.62.87 1.845 1.23 1.08 1.815 2.805 1.305 3.495.99.105-.78.42-1.305.765-1.605-2.67-.3-5.46-1.335-5.46-5.925 0-1.305.465-2.385 1.23-3.225-.12-.3-.54-1.53.12-3.18 0 0 1.005-.315 3.3 1.23.96-.27 1.98-.405 3-.405s2.04.135 3 .405c2.295-1.56 3.3-1.23 3.3-1.23.66 1.65.24 2.88.12 3.18.765.84 1.23 1.905 1.23 3.225 0 4.605-2.805 5.625-5.475 5.925.435.375.81 1.095.81 2.22 0 1.605-.015 2.895-.015 3.3 0 .315.225.69.825.57A12.02 12.02 0 0024 12c0-6.63-5.37-12-12-12z"/>
                </svg>
              </a>
              <a href="#" class="social-link" aria-label="LinkedIn">
                <svg viewBox="0 0 24 24" fill="currentColor">
                  <path d="M20.447 20.452h-3.554v-5.569c0-1.328-.027-3.037-1.852-3.037-1.853 0-2.136 1.445-2.136 2.939v5.667H9.351V9h3.414v1.561h.046c.477-.9 1.637-1.85 3.37-1.85 3.601 0 4.267 2.37 4.267 5.455v6.286zM5.337 7.433a2.062 2.062 0 01-2.063-2.065 2.064 2.064 0 112.063 2.065zm1.782 13.019H3.555V9h3.564v11.452zM22.225 0H1.771C.792 0 0 .774 0 1.729v20.542C0 23.227.792 24 1.771 24h20.451C23.2 24 24 23.227 24 22.271V1.729C24 .774 23.2 0 22.222 0h.003z"/>
                </svg>
              </a>
              <a href="#" class="social-link" aria-label="Twitter">
                <svg viewBox="0 0 24 24" fill="currentColor">
                  <path d="M23.953 4.57a10 10 0 01-2.825.775 4.958 4.958 0 002.163-2.723c-.951.555-2.005.959-3.127 1.184a4.92 4.92 0 00-8.384 4.482C7.69 8.095 4.067 6.13 1.64 3.162a4.822 4.822 0 00-.666 2.475c0 1.71.87 3.213 2.188 4.096a4.904 4.904 0 01-2.228-.616v.06a4.923 4.923 0 003.946 4.827 4.996 4.996 0 01-2.212.085 4.936 4.936 0 004.604 3.417 9.867 9.867 0 01-6.102 2.105c-.39 0-.779-.023-1.17-.067a13.995 13.995 0 007.557 2.209c9.053 0 13.998-7.496 13.998-13.985 0-.21 0-.42-.015-.63A9.935 9.935 0 0024 4.59z"/>
                </svg>
              </a>
            </div>
          </div>

          <!-- Quick Links -->
          <div class="footer__section">
            <h4>Shop</h4>
            <ul>
              <li><RouterLink to="/catalog">All Products</RouterLink></li>
              <li><RouterLink to="/catalog?category=electronics">Electronics</RouterLink></li>
              <li><RouterLink to="/catalog?category=clothing">Clothing</RouterLink></li>
              <li><RouterLink to="/catalog?category=home">Home & Garden</RouterLink></li>
            </ul>
          </div>

          <!-- Support -->
          <div class="footer__section">
            <h4>Support</h4>
            <ul>
              <li><a href="#">Help Center</a></li>
              <li><a href="#">Shipping Info</a></li>
              <li><a href="#">Returns</a></li>
              <li><a href="#">Track Order</a></li>
            </ul>
          </div>

          <!-- Company -->
          <div class="footer__section">
            <h4>Company</h4>
            <ul>
              <li><a href="#">About Us</a></li>
              <li><a href="#">Careers</a></li>
              <li><a href="#">Press</a></li>
              <li><a href="#">Contact</a></li>
            </ul>
          </div>

          <!-- Newsletter -->
          <div class="footer__section footer__newsletter">
            <h4>Stay Updated</h4>
            <p>Get exclusive offers and updates.</p>
            <form class="newsletter-form" @submit.prevent="handleSubscribe">
              <input 
                v-model="email"
                type="email"
                placeholder="Enter email"
                required
              >
              <button type="submit" class="btn btn--secondary">
                <span class="material-icons-outlined">send</span>
              </button>
            </form>
          </div>
        </div>

        <!-- Bottom Bar -->
        <div class="footer__bottom">
          <p>© {{ currentYear }} CloudRetail Enterprise. Built with Vue.js + .NET + Azure.</p>
          <div class="footer__links">
            <a href="#">Privacy Policy</a>
            <a href="#">Terms of Service</a>
            <a href="#">Cookie Policy</a>
          </div>
        </div>
      </div>
    </div>
  </footer>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useToastStore } from '@/stores/toast'

const toast = useToastStore()
const email = ref('')
const currentYear = computed(() => new Date().getFullYear())

function handleSubscribe() {
  if (email.value) {
    toast.success('Thanks for subscribing!')
    email.value = ''
  }
}
</script>

<style lang="scss" scoped>
.footer {
  position: relative;
  margin-top: auto;
  background: $dark-300;

  &__wave {
    svg {
      display: block;
      width: 100%;
      height: 60px;

      path {
        fill: $dark-300;
      }
    }
  }

  &__content {
    padding: 60px 0 30px;
  }

  &__grid {
    display: grid;
    grid-template-columns: 2fr 1fr 1fr 1fr 1.5fr;
    gap: 40px;

    @media (max-width: 1024px) {
      grid-template-columns: repeat(3, 1fr);
    }

    @media (max-width: 768px) {
      grid-template-columns: 1fr 1fr;
    }

    @media (max-width: 480px) {
      grid-template-columns: 1fr;
    }
  }

  &__brand {
    @media (max-width: 1024px) {
      grid-column: 1 / -1;
    }
  }

  &__logo {
    display: flex;
    align-items: center;
    gap: 10px;
    margin-bottom: 16px;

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

  &__tagline {
    color: $text-muted;
    font-size: 0.9rem;
    line-height: 1.7;
    margin-bottom: 20px;
    max-width: 300px;
  }

  &__social {
    display: flex;
    gap: 12px;

    .social-link {
      width: 40px;
      height: 40px;
      display: flex;
      align-items: center;
      justify-content: center;
      background: rgba(255, 255, 255, 0.05);
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-radius: 50%;
      color: $text-muted;
      transition: all 0.2s;

      svg {
        width: 18px;
        height: 18px;
      }

      &:hover {
        background: rgba(168, 85, 247, 0.2);
        border-color: $primary-500;
        color: $primary-400;
        transform: translateY(-3px);
      }
    }
  }

  &__section {
    h4 {
      color: $text-primary;
      font-size: 1rem;
      font-weight: 600;
      margin-bottom: 20px;
    }

    ul {
      list-style: none;

      li {
        margin-bottom: 12px;

        a {
          color: $text-muted;
          font-size: 0.9rem;
          transition: color 0.2s;

          &:hover {
            color: $primary-400;
          }
        }
      }
    }
  }

  &__newsletter {
    p {
      color: $text-muted;
      font-size: 0.9rem;
      margin-bottom: 16px;
    }

    .newsletter-form {
      display: flex;
      gap: 8px;

      input {
        flex: 1;
        padding: 12px 16px;
        background: $surface-light;
        border: 1px solid rgba(255, 255, 255, 0.1);
        border-radius: $radius-md;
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

      button {
        padding: 12px 16px;

        .material-icons-outlined {
          font-size: 18px;
        }
      }
    }
  }

  &__bottom {
    margin-top: 50px;
    padding-top: 24px;
    border-top: 1px solid rgba(255, 255, 255, 0.1);
    display: flex;
    justify-content: space-between;
    align-items: center;
    flex-wrap: wrap;
    gap: 16px;

    p {
      color: $text-muted;
      font-size: 0.85rem;
    }
  }

  &__links {
    display: flex;
    gap: 24px;

    a {
      color: $text-muted;
      font-size: 0.85rem;
      transition: color 0.2s;

      &:hover {
        color: $primary-400;
      }
    }

    @media (max-width: 480px) {
      flex-wrap: wrap;
      gap: 12px 24px;
    }
  }
}
</style>
