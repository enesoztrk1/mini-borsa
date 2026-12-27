import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'
import tailwindcss from "@tailwindcss/vite"; 

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()], 
    server: {
    proxy: {
      // /hubs ile başlayan istekleri backend'e yönlendirir
      "/hubs": { target: "http://localhost:5238", ws: true },
    },
  },
})
