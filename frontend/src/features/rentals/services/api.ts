import type { Delivery, Rental, ReturnInput } from '../types/rental'

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await fetch('/api' + path, options)
  if (!response.ok) {
    const problem = await response.json().catch(() => null)
    const messages = Object.values(problem?.errors ?? {}).flat()
    throw new Error(
      problem?.detail || messages[0] || problem?.title || 'Cannot reach the rental service. Please retry.',
    )
  }
  return response.json()
}

const post = (path: string, body: unknown) =>
  request<Rental>(path, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })
const rentalPath = (booking: string) => '/rentals/' + encodeURIComponent(booking)

export const api = {
  list: (signal: AbortSignal) => request<Rental[]>('/rentals', { signal }),
  details: (booking: string, signal: AbortSignal) => request<Rental>(rentalPath(booking), { signal }),
  categories: (signal: AbortSignal) => request<string[]>('/vehicle-categories', { signal }),
  deliver: (values: Delivery) => post('/rentals/deliveries', values),
  returnCar: (booking: string, values: ReturnInput) => post(rentalPath(booking) + '/return', values),
}
