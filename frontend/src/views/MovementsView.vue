<script setup>
import { ref, onMounted } from 'vue'
import { movementService } from '../services/movementService'
// Regla: llaves → named, sin llaves → default.

const movements = ref([]) // Aquí guardaremos los productos obtenidos de la API


onMounted(async () => {
  const response = await movementService.getAll()
  console.log(response)
  movements.value = response.data
}) 
</script>

<template>
  <h1>Movements</h1>
  <ul>
    <li v-for="movement in movements" :key="movement.id">
      {{ movement.type }} - {{ movement.quantity }} - {{ movement.id }}
    </li>
  </ul>
  
</template>