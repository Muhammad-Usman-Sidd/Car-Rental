import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { api } from '../services/api'
import type { Rental } from '../types/rental'

export const useRentals = () =>
  useQuery({
    queryKey: ['rentals'],
    queryFn: ({ signal }) => api.list(signal),
  })

export const useDetails = (booking: string, enabled: boolean) =>
  useQuery({
    enabled,
    queryKey: ['rentals', booking],
    queryFn: ({ signal }) => api.details(booking, signal),
    gcTime: 0,
  })

export const useCategories = () =>
  useQuery({
    queryKey: ['categories'],
    queryFn: ({ signal }) => api.categories(signal),
  })

export function useRentalMutation<T>(
  save: (values: T) => Promise<Rental>,
  onSaved: (rental: Rental) => void,
) {
  const client = useQueryClient()
  return useMutation({
    mutationFn: save,
    onSuccess: async (rental) => {
      await client.invalidateQueries({ queryKey: ['rentals'] })
      onSaved(rental)
    },
  })
}
