<script setup>
import { ref, onMounted } from 'vue'
import { movementService } from '../services/movementService'
// Regla: llaves → named, sin llaves → default.

const movements = ref([]) // Aquí guardaremos los productos obtenidos de la API
//Puede ser IN o OUT
const type = ref('') 
const quantity = ref(0)
const productId = ref(0)

onMounted(async () => {
  const response = await movementService.getAll()
  console.log(response)
  movements.value = response.data
}) 

const createMovement = async () => {
  const newMovement = {
    type: type.value,
    quantity: quantity.value,
    productId: productId.value 
  }
  const response = await movementService.create(newMovement)
  console.log(response)
  movements.value.push(response.data) // Agregamos el nuevo movimiento a la lista
}
</script>

<template>
  <h1>Movements</h1>
  <ul>
    <li v-for="movement in movements" :key="movement.id">
      {{ movement.type }} - {{ movement.quantity }} - {{ movement.id }}
    </li>
  </ul>
  <h2>Create New Movement</h2>
  <form @submit.prevent="createMovement">
    <input v-model="type" placeholder="Type (IN/OUT)" required />
    <input v-model.number="quantity" type="number" placeholder="Quantity" required />
    <input v-model.number="productId" type="number" placeholder="Product ID"/>
    <button type="submit">Create Movement</button>
  </form>
  
</template>