<template>
  <div
    class="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center p-4 z-50 animate-fade-in"
    @click.self="$emit('close')"
  >
    <div class="bg-white rounded-2xl shadow-2xl w-full max-w-2xl animate-scale-in">
      <!-- Modal Header -->
      <div class="flex justify-between items-center p-6 border-b border-gray-100">
        <h2
          class="text-2xl font-bold bg-gradient-to-r from-primary-600 to-accent-600 bg-clip-text text-transparent"
        >
          {{ note ? 'Edit Note' : 'Create New Note' }}
        </h2>
        <button
          class="p-2 text-gray-500 hover:text-gray-700 hover:bg-gray-100 rounded-lg transition-colors duration-200"
          @click="$emit('close')"
        >
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M6 18L18 6M6 6l12 12"
            />
          </svg>
        </button>
      </div>

      <!-- Modal Body -->
      <form class="p-6 space-y-5" @submit.prevent="handleSubmit">
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-2" for="title"> Title </label>
          <input
            id="title"
            v-model="title"
            type="text"
            class="w-full px-4 py-3 border border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-transparent transition-all duration-200 bg-gray-50 hover:bg-white"
            placeholder="Enter note title..."
            required
          />
        </div>

        <div>
          <label class="block text-sm font-medium text-gray-700 mb-2" for="content">
            Content
          </label>
          <textarea
            id="content"
            v-model="content"
            rows="8"
            class="w-full px-4 py-3 border border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-transparent transition-all duration-200 resize-none bg-gray-50 hover:bg-white"
            placeholder="Write your thoughts..."
          />
        </div>

        <!-- Modal Footer -->
        <div class="flex justify-end gap-3 pt-4">
          <button
            type="button"
            class="px-6 py-2.5 text-sm font-medium !text-gray-700 !bg-gray-100 hover:bg-gray-200 rounded-xl transition-all duration-200"
            @click="$emit('close')"
          >
            Cancel
          </button>
          <button
            type="submit"
            class="px-6 py-2.5 text-sm font-semibold !bg-blue-600 !text-white rounded-xl hover:!bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 transition-all duration-200 shadow-lg"
          >
            {{ note ? 'Update' : 'Create' }}
          </button>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import type { Note } from '@/stores/notes'

const props = defineProps<{
  note?: Note | null
}>()

const emit = defineEmits<{
  close: []
  save: [title: string, content: string]
}>()

const title = ref('')
const content = ref('')

watch(
  () => props.note,
  (newNote) => {
    if (newNote) {
      title.value = newNote.title
      content.value = newNote.content ?? ''
    } else {
      title.value = ''
      content.value = ''
    }
  },
  { immediate: true },
)

const handleSubmit = () => {
  emit('save', title.value, content.value)
}
</script>
