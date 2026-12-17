import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { Dialog } from '../../../components/Dialog'
import { dateTime, km, localNow } from '../../../lib/format'
import { useRentalMutation } from '../hooks/useRentals'
import { returnSchema } from '../schemas/forms'
import { api } from '../services/api'
import type { Rental, ReturnInput } from '../types/rental'
import { Field, FormActions } from './FormControls'
import { Vehicle } from './Vehicle'

export function ReturnForm({
  close,
  saved,
  rentals,
  initial,
}: {
  close: () => void
  saved: (r: Rental) => void
  rentals: Rental[]
  initial?: string
}) {
  const save = useRentalMutation(
    ({ bookingNumber, ...body }: ReturnInput & { bookingNumber: string }) =>
      api.returnCar(bookingNumber, body),
    saved,
  )
  const {
    register,
    watch,
    resetField,
    handleSubmit,
    formState: { errors },
  } = useForm({
    resolver: zodResolver(returnSchema),
    defaultValues: { bookingNumber: initial ?? '', returnDate: localNow() },
  })
  const booking = watch('bookingNumber')
  const rental = rentals.find((r) => r.bookingNumber === booking)

  function onBookingChange() {
    resetField('returnOdometer')
    resetField('returnDate')
    save.reset()
  }

  return (
    <Dialog title="Register return" close={close} busy={save.isPending}>
      {rentals.length === 0 ? (
        <p>There are no active rentals to return.</p>
      ) : (
        <form noValidate onSubmit={handleSubmit((values) => save.mutate(values))}>
          <Field label="Active rental" error={errors.bookingNumber?.message}>
            <select {...register('bookingNumber', { onChange: onBookingChange })} disabled={save.isPending}>
              <option value="">Select a booking</option>
              {rentals.map((r) => (
                <option key={r.bookingNumber} value={r.bookingNumber}>
                  {r.bookingNumber} · {r.registrationNumber}
                </option>
              ))}
            </select>
          </Field>
          {rental && (
            <div className="summary">
              <Vehicle category={rental.category} />
              <p>
                Delivered {dateTime(rental.deliveryDate)} at {km(rental.deliveryOdometer)}
              </p>
            </div>
          )}
          <div className="fields mt-5">
            <Field label="Return date and time" error={errors.returnDate?.message}>
              <input type="datetime-local" {...register('returnDate')} />
            </Field>
            <Field label="Return odometer (km)" error={errors.returnOdometer?.message}>
              <input type="number" min="0" {...register('returnOdometer', { valueAsNumber: true })} />
            </Field>
          </div>
          <FormActions
            label="Register return"
            busy={save.isPending}
            close={close}
            error={save.error}
            disabled={!!booking && !rental}
          />
        </form>
      )}
    </Dialog>
  )
}
