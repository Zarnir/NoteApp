import { defineStore } from 'pinia'
import { ref } from 'vue'
import apiClient from '@/api/client'

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(localStorage.getItem('token'))
  const username = ref<string | null>(localStorage.getItem('username'))

  const isAuthenticated = () => !!token.value

  const login = async (loginUsername: string, password: string) => {
    try {
      const response = await apiClient.post('/auth/login', {
        username: loginUsername,
        password,
      })
      token.value = response.data.token
      username.value = response.data.username
      localStorage.setItem('token', response.data.token)
      localStorage.setItem('username', response.data.username)
      return true
    } catch (error) {
      console.error('Login failed:', error)
      return false
    }
  }

  const register = async (registerUsername: string, password: string) => {
    try {
      const response = await apiClient.post('/auth/register', {
        username: registerUsername,
        password,
      })
      token.value = response.data.token
      username.value = response.data.username
      localStorage.setItem('token', response.data.token)
      localStorage.setItem('username', response.data.username)
      return true
    } catch (error) {
      console.error('Registration failed:', error)
      return false
    }
  }

  const logout = () => {
    token.value = null
    username.value = null
    localStorage.removeItem('token')
    localStorage.removeItem('username')
  }

  return {
    token,
    username,
    isAuthenticated,
    login,
    register,
    logout,
  }
})
