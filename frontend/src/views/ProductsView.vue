<script setup>
import { ref, onMounted } from 'vue'
import { productService } from '../services/productService' 
// Regla: llaves → named, sin llaves → default.

const products = ref([]) // Aquí guardaremos los productos obtenidos de la API
const name = ref('')
const price = ref(0)
const stock = ref(0)
const categoryId = ref(0)
const productIdToDelete = ref(0) // Nuevo estado para el ID del producto a eliminar

onMounted(async () => {
  const response = await productService.getAll()
  console.log(response)
  products.value = response.data
}) 

const createProduct = async () => {
  const newProduct = {
    name: name.value,
    price: price.value,
    stock: stock.value,
    categoryId: categoryId.value 
  }
  const response = await productService.create(newProduct)
  console.log(response)
  products.value.push(response.data) // Agregamos el nuevo producto a la lista
}
const deleteProduct = async () => {
  
  const response = await productService.remove(productIdToDelete.value) 
  console.log(response)
  products.value = products.value.filter(p => p.id !== productIdToDelete.value)
  //products repre
}
</script>

<template>
  <h1>Products</h1>
  <ul>
    <li v-for="product in products" :key="product.id">
      {{ product.name }} - {{ product.price }}
    </li>
  </ul>

  <h2>Create New Product</h2>
  <form @submit.prevent="createProduct">
    <input v-model="name" placeholder="Name" required />
    <input v-model.number="price" type="number" placeholder="Price" required />
    <input v-model.number="stock" type="number" placeholder="Stock" required />
    <input v-model.number="categoryId" type="number" placeholder="Category ID"/>
    <button type="submit">Create Product</button>
  </form>

  <h2>Delete product</h2>
  <form @submit.prevent="deleteProduct">
    <input v-model.number="productIdToDelete" type="number" placeholder="Product ID to delete" required />
    <button type="submit">Delete Product</button>
  </form>
  
</template>