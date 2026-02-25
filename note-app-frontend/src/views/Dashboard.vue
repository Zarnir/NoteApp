<template>
  <div class="min-h-screen bg-gradient-to-br from-gray-50 via-primary-50/20 to-accent-50/20">
    <!-- Modern Navigation -->
    <nav class="bg-white/80 backdrop-blur-md shadow-sm border-b border-gray-100 sticky top-0 z-50">
      <div class="container mx-auto px-4 py-4">
        <div class="flex justify-between items-center">
          <div class="flex items-center space-x-3">
            <div
              class="w-10 h-10 bg-gradient-to-br from-primary-500 to-accent-500 rounded-xl flex items-center justify-center shadow-lg"
            >
              <svg class="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path
                  stroke-linecap="round"
                  stroke-linejoin="round"
                  stroke-width="2"
                  d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"
                />
              </svg>
            </div>
            <div>
              <h1
                class="text-xl font-bold bg-gradient-to-r from-primary-600 to-accent-600 bg-clip-text text-transparent"
              >
                My Notes
              </h1>
              <p class="text-xs text-gray-500">Welcome back, {{ authStore.username }}</p>
            </div>
          </div>
          <button
            class="px-5 py-2.5 text-sm font-medium !text-gray-700 !bg-gray-100 hover:bg-gray-200 rounded-xl transition-all duration-200 flex items-center space-x-2"
            @click="handleLogout"
          >
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path
                stroke-linecap="round"
                stroke-linejoin="round"
                stroke-width="2"
                d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1"
              />
            </svg>
            <span>Logout</span>
          </button>
        </div>
      </div>
    </nav>

    <!-- Main Content -->
    <div class="container mx-auto px-4 py-8">
      <!-- Search and New Note -->
      <div class="mb-8 flex flex-col sm:flex-row gap-4 animate-slide-up">
        <div class="flex-1 relative">
          <svg
            class="absolute left-4 top-1/2 transform -translate-y-1/2 w-5 h-5 text-gray-400"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
            />
          </svg>
          <input
            v-model="searchTerm"
            type="text"
            placeholder="Search notes..."
            class="w-full pl-12 pr-4 py-3.5 bg-white border border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-transparent transition-all duration-200 shadow-sm hover:shadow"
            @input="handleSearch"
          />
        </div>
        <select
          v-model="sortBy"
          class="px-4 py-3.5 bg-white border border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-transparent transition-all duration-200 shadow-sm hover:shadow !text-gray-700 font-medium cursor-pointer"
        >
          <option value="created_desc">Newest First</option>
          <option value="created_asc">Oldest First</option>
          <option value="updated_desc">Recently Updated</option>
          <option value="updated_asc">Least Recently Updated</option>
        </select>
        <button
          class="px-6 py-3.5 !bg-blue-600 !text-white font-semibold rounded-xl hover:!bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 transition-all duration-200 shadow-lg flex items-center justify-center space-x-2"
          @click="openModal()"
        >
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M12 4v16m8-8H4"
            />
          </svg>
          <span>New Note</span>
        </button>
      </div>

      <!-- Loading State -->
      <div v-if="notesStore.loading" class="flex justify-center items-center py-20">
        <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-500" />
      </div>

      <!-- Empty State -->
      <div v-else-if="notesStore.notes.length === 0" class="text-center py-20 animate-fade-in">
        <div
          class="w-24 h-24 mx-auto mb-6 bg-gradient-to-br from-primary-100 to-accent-100 rounded-full flex items-center justify-center"
        >
          <svg
            class="w-12 h-12 text-primary-500"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"
            />
          </svg>
        </div>
        <h3 class="text-xl font-semibold text-gray-700 mb-2">No notes yet</h3>
        <p class="text-gray-500 mb-6">Create your first note to get started!</p>
        <button
          class="px-6 py-3 !bg-blue-600 !text-white font-semibold rounded-xl hover:!bg-blue-700 transition-all duration-200 shadow-lg"
          @click="openModal()"
        >
          Create Note
        </button>
      </div>

      <!-- Notes Grid -->
      <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6 animate-fade-in">
        <NoteCard
          v-for="note in sortedNotes"
          :key="note.id"
          :note="note"
          @edit="openModal(note)"
          @delete="handleDelete(note.id)"
        />
      </div>
    </div>

    <!-- Modal -->
    <NoteModal v-if="showModal" :note="selectedNote" @close="closeModal" @save="handleSave" />
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useNotesStore, type Note } from '@/stores/notes'
import NoteCard from '@/components/NoteCard.vue'
import NoteModal from '@/components/NoteModal.vue'

const router = useRouter()
const authStore = useAuthStore()
const notesStore = useNotesStore()

const searchTerm = ref('')
const sortBy = ref('created_desc')
const showModal = ref(false)
const selectedNote = ref<Note | null>(null)

const sortedNotes = computed(() => {
  const notes = [...notesStore.notes]

  switch (sortBy.value) {
    case 'created_asc':
      return notes.sort((a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime())
    case 'updated_desc':
      return notes.sort((a, b) => new Date(b.updatedAt).getTime() - new Date(a.updatedAt).getTime())
    case 'updated_asc':
      return notes.sort((a, b) => new Date(a.updatedAt).getTime() - new Date(b.updatedAt).getTime())
    case 'created_desc':
    default:
      return notes.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
  }
})

onMounted(() => {
  notesStore.fetchNotes()
})

const handleSearch = () => {
  notesStore.fetchNotes(searchTerm.value)
}

const openModal = (note?: Note) => {
  selectedNote.value = note ?? null
  showModal.value = true
}

const closeModal = () => {
  showModal.value = false
  selectedNote.value = null
}

const handleSave = async (title: string, content: string) => {
  if (selectedNote.value) {
    await notesStore.updateNote(selectedNote.value.id, title, content)
  } else {
    await notesStore.createNote(title, content)
  }
  closeModal()
}

const handleDelete = async (id: number) => {
  // eslint-disable-next-line no-alert
  if (window.confirm('Are you sure you want to delete this note?')) {
    await notesStore.deleteNote(id)
  }
}

const handleLogout = () => {
  authStore.logout()
  router.push('/')
}
</script>
