import { createRouter, createWebHistory } from 'vue-router'
import ProductsView from '@/views/ProductsView.vue'
import StockMovementView from '@/views/StockMovementView.vue'


export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: ProductsView },
    { path: '/movement', component: StockMovementView },
  ],
})