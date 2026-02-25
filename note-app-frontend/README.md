# Note App Frontend

Modern Vue 3 + TypeScript frontend for the Note App with Tailwind CSS styling.

## 🛠️ Tech Stack

- **Framework**: Vue 3 (Composition API)
- **Language**: TypeScript
- **Styling**: Tailwind CSS v4
- **State Management**: Pinia
- **Routing**: Vue Router
- **HTTP Client**: Axios
- **Build Tool**: Vite
- **Code Quality**: ESLint + Prettier (Airbnb style)

## 📁 Project Structure

```
src/
├── assets/           # Static assets (CSS, images)
├── components/       # Vue components
│   ├── NoteCard.vue    # Note display card
│   └── NoteModal.vue   # Note create/edit modal
├── router/          # Vue Router configuration
├── stores/          # Pinia stores
│   ├── auth.ts        # Authentication state
│   └── notes.ts       # Notes state
├── views/           # Page components
│   ├── Dashboard.vue  # Main notes dashboard
│   ├── Login.vue      # Login page
│   └── Register.vue   # Registration page
├── App.vue          # Root component
└── main.ts          # Application entry point
```

## 🚀 Getting Started

### Prerequisites

- Node.js 20+ and npm
- Backend API running (see [Backend README](../note-app-backend/README.md))

### Installation

```bash
# Install dependencies
npm install
```

### Development

```bash
# Start development server
npm run dev

# Access at http://localhost:5173
```

### Build

```bash
# Build for production
npm run build

# Preview production build
npm run preview
```

## 🔧 Configuration

### Environment Variables

Create a `.env` file in the root directory:

```env
# API URL for local development
VITE_API_URL=http://localhost:5000/api

# For Docker deployment
# VITE_API_URL=http://localhost:8080/api
```

**Important**: The API URL must match where your backend is running:
- **Local development**: `http://localhost:5000/api` (ASP.NET default port)
- **Docker**: `http://localhost:8080/api` (as configured in docker-compose)

### Tailwind CSS Configuration

The project uses Tailwind CSS v4 with PostCSS plugin. Configuration is in:
- `tailwind.config.js` - Tailwind configuration
- `postcss.config.js` - PostCSS configuration
- `src/assets/main.css` - Tailwind directives

Custom theme colors:
```css
--color-primary-50: #f0f9ff;
--color-primary-500: #3b82f6;
--color-accent-500: #8b5cf6;
```

## 📦 Scripts

| Command | Description |
|---------|-------------|
| `npm run dev` | Start development server |
| `npm run build` | Build for production |
| `npm run preview` | Preview production build |
| `npm run lint` | Check code with ESLint |
| `npm run lint:fix` | Fix ESLint issues |
| `npm run format` | Format code with Prettier |
| `npm run type-check` | Run TypeScript type checking |

## 🎨 UI Components

### NoteCard

Displays a single note with:
- Title and content preview
- Created date (relative: "Today", "2 days ago", etc.)
- Edit and delete buttons (appear on hover)
- Gradient footer with visual accent

**Props:**
```typescript
{
  note: {
    id: number
    title: string
    content: string
    createdAt: string
    updatedAt: string
  }
}
```

**Events:**
- `@edit` - Emitted when edit button clicked
- `@delete` - Emitted when delete button clicked

### NoteModal

Modal for creating/editing notes with:
- Title input
- Content textarea
- Save and cancel buttons
- Smooth animations

**Props:**
```typescript
{
  note?: {
    id: number
    title: string
    content: string
  } | null
}
```

**Events:**
- `@close` - Emitted when modal should close
- `@save(title: string, content: string)` - Emitted when saving

## 🗂️ State Management

### Auth Store (`stores/auth.ts`)

Manages user authentication state:

```typescript
// Actions
login(username: string, password: string): Promise<void>
register(username: string, password: string): Promise<void>
logout(): void

// Getters
isAuthenticated: boolean
username: string
token: string
```

### Notes Store (`stores/notes.ts`)

Manages notes state and API calls:

```typescript
// Actions
fetchNotes(search?: string): Promise<void>
createNote(title: string, content: string): Promise<void>
updateNote(id: number, title: string, content: string): Promise<void>
deleteNote(id: number): Promise<void>

// State
notes: Note[]
loading: boolean
error: string | null
```

## 🔐 Authentication

The app uses JWT token authentication:

1. User logs in via Login page
2. Token is stored in localStorage
3. Token is attached to all API requests via Axios interceptor
4. On 401 errors, user is redirected to login page

**Token Storage:**
```typescript
localStorage.setItem('token', token)
localStorage.getItem('token')
localStorage.removeItem('token')
```

## 🎯 Features

### Dashboard

- **Search**: Real-time search by note title
- **Sorting**: Sort by:
  - Newest First (default)
  - Oldest First
  - Recently Updated
  - Least Recently Updated
- **Create**: Click "New Note" button
- **Edit**: Click edit icon on note card
- **Delete**: Click delete icon (with confirmation)

### Responsive Design

- **Mobile**: Single column grid, stacked controls
- **Tablet**: 2-column grid
- **Desktop**: 3-column grid, expanded layout

### Animations

- Fade-in on page load
- Scale-in on note cards
- Slide-up on controls
- Hover effects on interactive elements

## 🧪 Code Quality

### ESLint Configuration

Using Airbnb TypeScript style guide:
- TypeScript ESLint rules
- Vue 3 recommended rules
- Prettier integration
- Custom rules for project needs

**Configuration files:**
- `eslint.config.js` - ESLint configuration
- `.prettierrc.json` - Prettier configuration

### Type Safety

The project is fully typed with TypeScript:
- Interface definitions for all data models
- Type-safe API calls
- Type-safe store actions
- Strict mode enabled

## 🐳 Docker

### Development

```bash
# Run frontend only (requires backend running separately)
docker build -t note-app-frontend .
docker run -p 3000:80 note-app-frontend
```

### Production

The Dockerfile builds and serves the app:
1. **Build stage**: Compile Vue app with Vite
2. **Serve stage**: Use Vite preview server

```dockerfile
FROM node:20-alpine
# Build and serve Vue app with Vite preview
```

## 🔧 Troubleshooting

### Common Issues

**CORS Errors:**
- Ensure backend CORS is configured to allow frontend origin
- Check API URL in `.env` matches backend URL

**Tailwind Classes Not Working:**
- Ensure PostCSS config is correct
- Check `@tailwindcss/postcss` is installed
- Verify Tailwind directives in `main.css`

**401 Unauthorized:**
- Token may be expired or invalid
- Log out and log back in
- Check token is being sent in request headers

**Build Errors:**
- Clear node_modules: `rm -rf node_modules && npm install`
- Clear Vite cache: `rm -rf node_modules/.vite`
- Check Node.js version: `node --version` (should be 20+)

## 📝 Development Guidelines

### Component Guidelines

1. Use Composition API with `<script setup>`
2. Define props with `defineProps<T>()`
3. Define emits with `defineEmits<T>()`
4. Use TypeScript interfaces for type safety
5. Keep components focused and reusable

### Naming Conventions

- **Components**: PascalCase (e.g., `NoteCard.vue`)
- **Files**: kebab-case (e.g., `auth-service.ts`)
- **Variables**: camelCase (e.g., `userName`)
- **Constants**: UPPER_SNAKE_CASE (e.g., `API_BASE_URL`)

### Best Practices

- Use composables for reusable logic
- Keep store actions simple and focused
- Handle errors gracefully with user feedback
- Use loading states for async operations
- Write semantic HTML
- Use Tailwind utility classes, avoid custom CSS
- Follow Airbnb style guide

## 🚀 Performance

### Optimizations

- **Code Splitting**: Automatic route-based splitting
- **Tree Shaking**: Unused code eliminated
- **Lazy Loading**: Routes loaded on demand
- **Minification**: Production build minified
- **Compression**: Production optimized

### Bundle Size

Approximate production bundle sizes:
- JavaScript: ~150KB (gzipped)
- CSS: ~10KB (gzipped)
- Total: ~160KB (gzipped)

## 📖 Learn More

- [Vue 3 Documentation](https://vuejs.org/)
- [TypeScript Documentation](https://www.typescriptlang.org/)
- [Tailwind CSS Documentation](https://tailwindcss.com/)
- [Pinia Documentation](https://pinia.vuejs.org/)
- [Vite Documentation](https://vitejs.dev/)

---

**For backend documentation, see [Backend README](../note-app-backend/README.md)**
