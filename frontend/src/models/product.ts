export interface Product {
  id: string
  name: string
  sku: string
  active: boolean
}

export interface CreateProduct {
  name: string
  sku: string
}