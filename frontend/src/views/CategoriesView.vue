<script setup>
import { ref, onMounted } from 'vue'
import { categoryService } from '../services/categoryService' 
// Regla: llaves → named, sin llaves → default.

const categories = ref([]) // Aquí guardaremos las categorias obtenidas de la API


onMounted(async () => {
  const response = await categoryService.getAll()
  console.log(response)
  categories.value = response.data
}) 
</script>

<template>
  <h1>Categories</h1>
  <ul>
    <li v-for="category in categories" :key="category.id">
      {{ category.name }}
    </li>
  </ul>
  
</template>