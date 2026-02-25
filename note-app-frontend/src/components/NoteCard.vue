<template>
  <div
    class="group bg-white rounded-2xl shadow-sm hover:shadow-xl transition-all duration-300 border border-gray-100 overflow-hidden animate-scale-in hover:-translate-y-1"
  >
    <!-- Note Header -->
    <div class="p-6 pb-4">
      <div class="flex justify-between items-start mb-3">
        <h3 class="text-lg font-semibold text-gray-800 line-clamp-2 flex-1 pr-2">
          {{ note.title }}
        </h3>
        <div class="flex gap-2 opacity-0 group-hover:opacity-100 transition-opacity duration-200">
          <button
            class="p-2 !text-blue-600 hover:!bg-blue-50 rounded-lg transition-colors duration-200"
            title="Edit"
            @click="$emit('edit')"
          >
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path
                stroke-linecap="round"
                stroke-linejoin="round"
                stroke-width="2"
                d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z"
              />
            </svg>
          </button>
          <button
            class="p-2 !text-red-600 hover:!bg-red-50 rounded-lg transition-colors duration-200"
            title="Delete"
            @click="$emit('delete')"
          >
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path
                stroke-linecap="round"
                stroke-linejoin="round"
                stroke-width="2"
                d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"
              />
            </svg>
          </button>
        </div>
      </div>

      <!-- Note Content -->
      <p class="text-gray-600 text-sm line-clamp-3 mb-4 leading-relaxed">
        {{ note.content ?? 'No content' }}
      </p>
    </div>

    <!-- Note Footer -->
    <div class="px-6 py-3 bg-gradient-to-r from-gray-50 to-primary-50/30 border-t border-gray-100">
      <div class="flex items-center justify-between text-xs">
        <div class="flex items-center text-gray-500">
          <svg class="w-4 h-4 mr-1.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"
            />
          </svg>
          <span>{{ formatDate(note.createdAt) }}</span>
        </div>
        <div class="w-2 h-2 bg-primary-400 rounded-full" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { Note } from '@/stores/notes'

defineProps<{
  note: Note
}>()

defineEmits<{
  edit: []
  delete: []
}>()

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  const now = new Date()
  const diffMs = now.getTime() - date.getTime()
  const diffDays = Math.floor(diffMs / (1000 * 60 * 60 * 24))

  if (diffDays === 0) {
    return 'Today'
  }
  if (diffDays === 1) {
    return 'Yesterday'
  }
  if (diffDays < 7) {
    return `${diffDays} days ago`
  }
  return date.toLocaleDateString()
}
</script>
