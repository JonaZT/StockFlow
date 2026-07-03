<script setup>
import { ref, onMounted } from 'vue'
import { productService } from '../services/productService' 
// Regla: llaves → named, sin llaves → default.

const products = ref([]) // Aquí guardaremos los productos obtenidos de la API


onMounted(async () => {
  const response = await productService.getAll()
  console.log(response)
  products.value = response.data
}) 
</script>

<template>
  <h1>Products</h1>
  <ul>
    <li v-for="product in products" :key="product.id">
      {{ product.name }} - {{ product.price }}
    </li>
  </ul>
  
</template>