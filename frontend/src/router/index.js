import { createRouter, createWebHistory } from 'vue-router'
import ProductsView from '../views/ProductsView.vue'
import CategoriesView from '../views/CategoriesView.vue'
import MovementsView from '../views/MovementsView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'products',
      component: ProductsView,
    },
     {
      path: '/categories',
      name: 'categories',
      component: CategoriesView,
    },
     {
      path: '/movements',
      name: 'movements',
      component: MovementsView,
    },
  ],
})

export default router
