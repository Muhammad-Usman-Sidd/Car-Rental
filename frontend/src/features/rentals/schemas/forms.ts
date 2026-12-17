import { z } from 'zod'

const required = z.string().trim().min(1, 'This field is required.')
const date = z.iso
  .datetime({ local: true, precision: -1, error: 'Choose a valid date and time.' })
  .transform((value) => new Date(value).toISOString())
const odometer = z
  .number({ error: 'Enter an odometer reading.' })
  .int('Enter whole kilometres.')
  .min(0, 'Enter a non-negative reading.')
  .max(2147483647, 'Reading is too large.')

export const deliverySchema = z.object({
  bookingNumber: required.max(64).regex(/^[A-Za-z0-9_-]+$/, 'Use letters, digits, hyphens or underscores.'),
  registrationNumber: required.max(32),
  customerPersonalId: required.max(100),
  category: required,
  deliveryDate: date,
  deliveryOdometer: odometer,
})

export const returnSchema = z.object({
  bookingNumber: required,
  returnDate: date,
  returnOdometer: odometer,
})
