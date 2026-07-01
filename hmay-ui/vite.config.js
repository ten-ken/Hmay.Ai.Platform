import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [
    vue(),
    {
      name: 'spa-fallback',
      configureServer(server) {
        // This middleware runs BEFORE the proxy, rewriting SPA page routes
        // so the proxy never forwards them to the backend.
        server.middlewares.use((req, _res, next) => {
          const urlPath = req.url.split('?')[0]
          // GET /biz/<page> with no sub-path → SPA route, serve index.html
          if (req.method === 'GET' && /^\/biz\/[^/]+$/.test(urlPath)) {
            req.url = '/index.html'
          }
          next()
        })
      }
    }
  ],
  server: {
    port: 15173,
    proxy: {
      // 所有 /api 请求统一转发到 YARP 网关服务（8000 端口）
      '/api': { target: 'http://127.0.0.1:8000', changeOrigin: true }
    }
  }
})
