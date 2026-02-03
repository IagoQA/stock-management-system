import { api } from './api'
import type { CreateMovement } from '@/models/movement'

export const movementService = {
  async create(payload: CreateMovement) {
    await api.post('/movements', payload)
  },
}