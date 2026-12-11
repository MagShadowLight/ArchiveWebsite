import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': {
        target: 'http://localhost:5239',
        changeOrigin: true,
        secure: false,
      }
    },
    middlewareMode: false
  }
})
