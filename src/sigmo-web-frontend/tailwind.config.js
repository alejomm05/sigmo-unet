/** @type {import('tailwindcss').Config} */
export default {
  darkMode: 'class',
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}'],
  theme: {
    extend: {
      colors: {
        brand: {
          primary: '#5C3A21', // Saddle Brown (Marrón Cuero) - botones principales, header
          dark: '#3E2723', // Espresso Brown (Marrón Café) - hover, fondo modo oscuro
          accent: '#A47148', // Caramel Tan (Marrón Caramelo) - acentos, gráficos, logo oscuro
          milk: '#FFFFFF', // Pure Milk White - tarjetas y fondos claros
          cream: '#FAF7F2', // Warm Cream - canvas general, filas alternas
          sand: '#E6DDD3', // Sandstone - bordes, divisores, inputs
        },
      },
      fontFamily: {
        sans: ['Inter', 'system-ui', 'sans-serif'],
        display: ['"Plus Jakarta Sans"', 'Inter', 'sans-serif'],
      },
    },
  },
  plugins: [],
};
