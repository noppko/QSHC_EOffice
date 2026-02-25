/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./Pages/**/*.cshtml",
    "./Views/**/*.cshtml",
    "./Areas/**/*.cshtml",
    "./wwwroot/js/**/*.js"
  ],
  theme: {
    extend: {
      colors: {
        // QSHC Brand Colors
        'qshc': {
          'primary': '#1e40af',    // Blue 800
          'secondary': '#3b82f6',  // Blue 500
          'accent': '#8b5cf6',     // Violet 500
          'success': '#10b981',    // Emerald 500
          'warning': '#f59e0b',    // Amber 500
          'danger': '#ef4444',     // Red 500
          'info': '#06b6d4',       // Cyan 500
        }
      },
      fontFamily: {
        'sans': ['Kanit', 'Tahoma', 'Arial', 'sans-serif'],
        'heading': ['Kanit', 'sans-serif'],
        'kanit': ['Kanit', 'sans-serif'],
      },
      screens: {
        'xs': '475px',
        'sm': '640px',
        'md': '768px',
        'lg': '1024px',
        'xl': '1280px',
        '2xl': '1536px',
      }
    },
  },
  plugins: [
    require('@tailwindcss/forms'),
    require('@tailwindcss/typography'),
  ],
}
