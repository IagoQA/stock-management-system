<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { productService } from '@/services/product.service'
import { movementService } from '@/services/movement.service'
import type { Product } from '@/models/product'

const products = ref<Product[]>([])
const productId = ref('')
const quantity = ref(0)
const type = ref<'ENTRY' | 'EXIT'>('ENTRY')

onMounted(async () => {
    products.value = await productService.getAll()
})

const submit = async () => {
    if (!productId.value || quantity.value <= 0) return

    await movementService.create({
        productId: productId.value,
        quantity: quantity.value,
        type: type.value,
    })

    quantity.value = 0
}
</script>

<template>
    <div class="container">
        <h1>Movimentação de Estoque</h1>

        <select v-model="productId">
            <option value="">Selecione um produto</option>
            <option v-for="p in products" :key="p.id" :value="p.id">
                {{ p.name }}
            </option>
        </select>

        <input type="number" v-model.number="quantity" placeholder="Quantidade" />

        <select v-model="type">
            <option value="ENTRY">Entrada</option>
            <option value="EXIT">Saída</option>
        </select>

        <button @click="submit">Registrar</button>
    </div>
</template>

<style scoped>
.container {
    max-width: 400px;
    margin: auto;
    display: flex;
    flex-direction: column;
    gap: 8px;
}
</style>