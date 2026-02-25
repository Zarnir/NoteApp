import { defineStore } from 'pinia'
import { ref } from 'vue'
import apiClient from '@/api/client'

export interface Note {
  id: number
  userId: number
  title: string
  content?: string
  createdAt: string
  updatedAt: string
}

export const useNotesStore = defineStore('notes', () => {
  const notes = ref<Note[]>([])
  const loading = ref(false)

  const fetchNotes = async (searchTerm?: string) => {
    loading.value = true
    try {
      const params = searchTerm ? { search: searchTerm } : {}
      const response = await apiClient.get('/notes', { params })
      notes.value = response.data
    } catch (error) {
      console.error('Failed to fetch notes:', error)
    } finally {
      loading.value = false
    }
  }

  const createNote = async (title: string, content?: string) => {
    try {
      const response = await apiClient.post('/notes', { title, content })
      notes.value.unshift(response.data)
      return true
    } catch (error) {
      console.error('Failed to create note:', error)
      return false
    }
  }

  const updateNote = async (id: number, title: string, content?: string) => {
    try {
      const response = await apiClient.put(`/notes/${id}`, {
        title,
        content,
      })
      const index = notes.value.findIndex((n) => n.id === id)
      if (index !== -1) {
        notes.value[index] = response.data
      }
      return true
    } catch (error) {
      console.error('Failed to update note:', error)
      return false
    }
  }

  const deleteNote = async (id: number) => {
    try {
      await apiClient.delete(`/notes/${id}`)
      notes.value = notes.value.filter((n) => n.id !== id)
      return true
    } catch (error) {
      console.error('Failed to delete note:', error)
      return false
    }
  }

  return {
    notes,
    loading,
    fetchNotes,
    createNote,
    updateNote,
    deleteNote,
  }
})
