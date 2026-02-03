import { api } from './api'
import type { Product, CreateProduct } from '@/models/product'

export const productService = {
  async getAll(): Promise<Product[]> {
    const response = await api.get<Product[]>('/products')
    return response.data
  },

  async create(payload: CreateProduct): Promise<Product> {
    const response = await api.post<Product>('/products', payload)
    return response.data
  },
}