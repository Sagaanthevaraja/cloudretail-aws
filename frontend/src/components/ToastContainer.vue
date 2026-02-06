<template>
  <div class="toast-container">
    <TransitionGroup name="toast">
      <div 
        v-for="toast in toastStore.toasts" 
        :key="toast.id"
        class="toast"
        :class="`toast--${toast.type}`"
      >
        <span class="toast-icon material-icons-outlined">
          {{ getIcon(toast.type) }}
        </span>
        <span class="toast-message">{{ toast.message }}</span>
        <button class="toast-close" @click="toastStore.remove(toast.id)">
          <span class="material-icons-outlined">close</span>
        </button>
      </div>
    </TransitionGroup>
  </div>
</template>

<script setup lang="ts">
import { useToastStore, type Toast } from '@/stores/toast'

const toastStore = useToastStore()

function getIcon(type: Toast['type']): string {
  const icons = {
    success: 'check_circle',
    error: 'error',
    warning: 'warning',
    info: 'info'
  }
  return icons[type]
}
</script>

<style lang="scss" scoped>
.toast-container {
  position: fixed;
  top: 100px;
  right: 24px;
  z-index: 400;
  display: flex;
  flex-direction: column;
  gap: 12px;
  max-width: 400px;

  @media (max-width: 480px) {
    right: 16px;
    left: 16px;
    max-width: none;
  }
}

.toast {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px 20px;
  background: $surface;
  border-radius: $radius-md;
  box-shadow: $shadow-lg;
  border-left: 4px solid;

  &--success {
    border-left-color: $success;
    .toast-icon { color: $success; }
  }

  &--error {
    border-left-color: $error;
    .toast-icon { color: $error; }
  }

  &--warning {
    border-left-color: $warning;
    .toast-icon { color: $warning; }
  }

  &--info {
    border-left-color: $info;
    .toast-icon { color: $info; }
  }

  .toast-icon {
    font-size: 22px;
  }

  .toast-message {
    flex: 1;
    font-size: 0.9rem;
    color: $text-primary;
  }

  .toast-close {
    background: none;
    border: none;
    color: $text-muted;
    cursor: pointer;
    padding: 4px;
    transition: color 0.2s;

    .material-icons-outlined {
      font-size: 18px;
    }

    &:hover {
      color: $text-primary;
    }
  }
}

// Transitions
.toast-enter-active {
  animation: slideIn 0.3s ease-out;
}

.toast-leave-active {
  animation: slideOut 0.2s ease-in forwards;
}

@keyframes slideIn {
  from {
    opacity: 0;
    transform: translateX(100px);
  }
  to {
    opacity: 1;
    transform: translateX(0);
  }
}

@keyframes slideOut {
  from {
    opacity: 1;
    transform: translateX(0);
  }
  to {
    opacity: 0;
    transform: translateX(100px);
  }
}
</style>
