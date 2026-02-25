<template>
  <div
    class="min-h-screen bg-gradient-to-br from-blue-50 via-white to-purple-50 flex items-center justify-center p-4"
  >
    <div class="w-full max-w-md">
      <!-- Logo/Title -->
      <div class="text-center mb-8 animate-fade-in">
        <h1
          class="text-4xl font-bold bg-gradient-to-r from-blue-600 to-purple-600 bg-clip-text text-transparent mb-2"
        >
          NotesApp
        </h1>
        <p class="text-gray-600 text-sm">Your thoughts, beautifully organized</p>
      </div>

      <!-- Main Card -->
      <div
        class="bg-white/80 backdrop-blur-sm rounded-2xl shadow-xl border border-gray-100 overflow-hidden animate-slide-up"
      >
        <!-- Tab Switcher -->
        <div class="flex p-1 m-4 bg-gray-100 rounded-xl">
          <button
            type="button"
            :class="[
              'flex-1 px-4 py-2.5 font-semibold rounded-lg transition-all duration-200',
              isLogin
                ? 'bg-white !text-blue-600 shadow-sm'
                : 'bg-transparent !text-gray-800 hover:!text-gray-900',
            ]"
            @click="isLogin = true"
          >
            Sign In
          </button>
          <button
            type="button"
            :class="[
              'flex-1 px-4 py-2.5 font-semibold rounded-lg transition-all duration-200',
              !isLogin
                ? 'bg-white !text-blue-600 shadow-sm'
                : 'bg-transparent !text-gray-800 hover:!text-gray-900',
            ]"
            @click="isLogin = false"
          >
            Sign Up
          </button>
        </div>

        <!-- Form -->
        <form class="p-6 pt-2 space-y-4" @submit.prevent="handleSubmit">
          <div>
            <label for="username" class="block text-sm font-medium text-gray-700 mb-1.5">
              Username
            </label>
            <input
              id="username"
              v-model="username"
              type="text"
              class="w-full px-4 py-3 border border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-transparent transition-all duration-200 bg-gray-50 hover:bg-white"
              placeholder="Enter your username"
              required
            />
          </div>

          <div>
            <label for="password" class="block text-sm font-medium text-gray-700 mb-1.5">
              Password
            </label>
            <input
              id="password"
              v-model="password"
              type="password"
              class="w-full px-4 py-3 border border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-transparent transition-all duration-200 bg-gray-50 hover:bg-white"
              placeholder="Enter your password"
              required
            />
          </div>

          <button
            type="submit"
            class="w-full !bg-blue-600 !text-white font-semibold py-3.5 px-4 rounded-xl hover:!bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 transition-all duration-200 shadow-lg"
          >
            {{ isLogin ? 'Sign In' : 'Create Account' }}
          </button>
        </form>

        <!-- Error Message -->
        <div
          v-if="error"
          class="mx-6 mb-6 p-4 bg-red-50 border border-red-100 text-red-700 rounded-xl text-sm animate-scale-in"
        >
          <div class="flex items-start">
            <svg class="w-5 h-5 mr-2 flex-shrink-0" fill="currentColor" viewBox="0 0 20 20">
              <path
                fill-rule="evenodd"
                d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z"
                clip-rule="evenodd"
              />
            </svg>
            <span>{{ error }}</span>
          </div>
        </div>
      </div>

      <!-- Footer -->
      <p class="text-center mt-6 text-sm text-gray-500 animate-fade-in">
        {{ isLogin ? "Don't have an account?" : 'Already have an account?' }}
        <button
          type="button"
          class="!text-blue-600 font-semibold hover:!text-blue-700 transition-colors"
          @click="isLogin = !isLogin"
        >
          {{ isLogin ? 'Sign Up' : 'Sign In' }}
        </button>
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = useRouter()
const authStore = useAuthStore()

const isLogin = ref(true)
const username = ref('')
const password = ref('')
const error = ref('')

const handleSubmit = async () => {
  error.value = ''

  const success = isLogin.value
    ? await authStore.login(username.value, password.value)
    : await authStore.register(username.value, password.value)

  if (success) {
    router.push('/dashboard')
  } else {
    error.value = isLogin.value
      ? 'Invalid username or password'
      : 'Username already exists or registration failed'
  }
}
</script>
