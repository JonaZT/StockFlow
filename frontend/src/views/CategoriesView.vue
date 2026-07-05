<script setup>
import { ref, onMounted } from 'vue'
import { categoryService } from '../services/categoryService' 
// Regla: llaves → named, sin llaves → default.

const categories = ref([]) // Aquí guardaremos las categorias obtenidas de la API

const name = ref('')
const categoryIdToDelete = ref(0) // Nuevo estado para el ID de la categoria a eliminar


onMounted(async () => {
  const response = await categoryService.getAll()
  console.log(response)
  categories.value = response.data

})
const createCategory = async () => {
  const newCategory = {
    name: name.value
  }
  const response = await categoryService.create(newCategory)
  console.log(response)
  categories.value.push(response.data) // Agregamos la nueva categoria a la lista
}
const deleteCategory= async() => {
  const response = await categoryService.remove(categoryIdToDelete.value) 
  console.log(response)
  categories.value = categories.value.filter(c => c.id !== categoryIdToDelete.value)
}
</script>

<template>
  <h1>Categories</h1>
  <ul>
    <li v-for="category in categories" :key="category.id">
      {{ category.name }}
    </li>
  </ul>

  <h2>Create New Category</h2>
  <form @submit.prevent="createCategory">
    <input v-model="name" placeholder="Name" required />
    <button type="submit">Create Category</button>
  </form>

  <h2>Delete Category</h2>
  <form @submit.prevent="deleteCategory">
    <input v-model.number="categoryIdToDelete" type="number" placeholder="Category ID to delete" required />
    <button type="submit">Delete Category</button>
  </form>
  
</template>