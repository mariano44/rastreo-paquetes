import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  // En desarrollo, las llamadas a /api se envían a ASP.NET Core.
  server: { port: 5173, strictPort: true, proxy: { '/api': 'http://localhost:5080' } },
})
