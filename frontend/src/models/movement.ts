export interface CreateMovement {
  productId: string
  quantity: number
  type: 'ENTRY' | 'EXIT'
}