import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { Dialog } from '../../../components/Dialog'
import { categoryName, localNow } from '../../../lib/format'
import { useCategories, useRentalMutation } from '../hooks/useRentals'
import { deliverySchema } from '../schemas/forms'
import { api } from '../services/api'
import type { Rental } from '../types/rental'
import { Field, FormActions } from './FormControls'

export function DeliveryForm({ close, saved }: { close: () => void; saved: (r: Rental) => void }) {
  const categories = useCategories()
  const save = useRentalMutation(api.deliver, saved)
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm({
    resolver: zodResolver(deliverySchema),
    defaultValues: { deliveryDate: localNow() },
  })
  return (
    <Dialog title="Register delivery" close={close} busy={save.isPending}>
      <form noValidate onSubmit={handleSubmit((values) => save.mutate(values))}>
        <div className="fields">
          <Field label="Booking number" error={errors.bookingNumber?.message}>
            <input {...register('bookingNumber')} placeholder="BK-1042" />
          </Field>
          <Field label="Registration number" error={errors.registrationNumber?.message}>
            <input {...register('registrationNumber')} placeholder="ABC 123" />
          </Field>
          <Field label="Customer ID number" error={errors.customerPersonalId?.message}>
            <input {...register('customerPersonalId')} autoComplete="off" />
          </Field>
          <Field label="Vehicle category" error={errors.category?.message}>
            <select {...register('category')}>
              <option value="">{categories.isPending ? 'Loading…' : 'Select category'}</option>
              {categories.data?.map((c) => (
                <option key={c} value={c}>
                  {categoryName(c)}
                </option>
              ))}
            </select>
          </Field>
          <Field label="Delivery date and time" error={errors.deliveryDate?.message}>
            <input type="datetime-local" {...register('deliveryDate')} />
          </Field>
          <Field label="Delivery odometer (km)" error={errors.deliveryOdometer?.message}>
            <input type="number" min="0" {...register('deliveryOdometer', { valueAsNumber: true })} />
          </Field>
        </div>
        {categories.isError && (
          <p className="alert">
            Unable to load categories.{' '}
            <button type="button" className="underline" onClick={() => categories.refetch()}>
              Retry
            </button>
          </p>
        )}
        <FormActions
          label="Register delivery"
          close={close}
          busy={save.isPending}
          disabled={!categories.data}
          error={save.error}
        />
      </form>
    </Dialog>
  )
}
