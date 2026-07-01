/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{vue,js,ts,jsx,tsx}'],
  theme: {
    extend: {
      colors: {
        primary: {
          DEFAULT: '#233948',
          50: '#f3f5f7',
          100: '#e1e7eb',
          200: '#c3cfd7',
          300: '#9aafbc',
          400: '#6d889b',
          500: '#4d6b80',
          600: '#3d5567',
          700: '#324453',
          800: '#2a3845',
          900: '#233948'
        }
      },
      boxShadow: {
        card: '0 4px 20px rgba(35, 57, 72, 0.08)'
      }
    }
  },
  plugins: []
}
