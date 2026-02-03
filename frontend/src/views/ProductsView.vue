<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { productService } from '@/services/product.service'
import type { Product, CreateProduct } from '@/models/product'

const products = ref<Product[]>([])
const form = ref<CreateProduct>({
  name: '',
  sku: '',
})

const loadProducts = async () => {
  products.value = await productService.getAll()
}

const submit = async () => {
  if (!form.value.name || !form.value.sku) return

  await productService.create(form.value)
  form.value = { name: '', sku: '' }
  await loadProducts()
}

onMounted(loadProducts)
</script>

<template>
  <div class="container">
    <h1>Produtos</h1>

    <form @submit.prevent="submit" class="form">
      <input v-model="form.name" placeholder="Nome do produto" />
      <input v-model="form.sku" placeholder="SKU" />
      <button type="submit">Adicionar</button>
    </form>

    <table>
      <thead>
        <tr>
          <th>Nome</th>
          <th>SKU</th>
          <th>Status</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="p in products" :key="p.id">
          <td>{{ p.name }}</td>
          <td>{{ p.sku }}</td>
          <td>{{ p.active ? 'Ativo' : 'Inativo' }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.container {
  max-width: 800px;
  margin: auto;
}

.form {
  display: flex;
  gap: 8px;
  margin-bottom: 16px;
}

input {
  padding: 6px;
}

button {
  padding: 6px 12px;
  cursor: pointer;
}
</style>