export type Delivery = {
  bookingNumber: string
  registrationNumber: string
  customerPersonalId: string
  category: string
  deliveryDate: string
  deliveryOdometer: number
}

export type ReturnInput = { returnDate: string; returnOdometer: number }

export type Price = {
  billableDays: number
  distanceKm: number
  dailyCharges: number
  distanceCharges: number
  totalPrice: number
}

export type Rental = Omit<Delivery, 'customerPersonalId'> & {
  customerPersonalId: string | null
} & (
    | { status: 'Active'; returnDate: null; returnOdometer: null; price: null }
    | ({ status: 'Completed'; price: Price } & ReturnInput)
  )
