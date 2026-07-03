<script setup>
import { RouterLink, RouterView } from 'vue-router' 
</script>

<template>
  <nav>
    <RouterLink to="/">Products</RouterLink>  
    <RouterLink to="/categories">Categories</RouterLink>
    <RouterLink to="/movements">Movements</RouterLink>
  </nav>

  <RouterView />
</template>

<style scoped>
nav {
  display: flex;
  gap: 1rem;
  padding: 1rem;
  background: #1e3a8a;
}

nav a {
  color: white;
  text-decoration: none;
  font-weight: 600;
}
</style>