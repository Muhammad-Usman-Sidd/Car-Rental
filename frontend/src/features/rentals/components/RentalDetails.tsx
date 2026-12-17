import { CheckCircle2 } from 'lucide-react'
import { Dialog } from '../../../components/Dialog'
import { dateTime, km, money, charge } from '../../../lib/format'
import { useDetails } from '../hooks/useRentals'
import type { Rental } from '../types/rental'
import { Status, Vehicle } from './Vehicle'

export function RentalDetails({
  booking,
  receipt,
  close,
  returnCar,
}: {
  booking: string
  receipt?: Rental
  close: () => void
  returnCar: (booking: string) => void
}) {
  const details = useDetails(booking, !receipt)
  const rental = receipt ?? details.data
  const price = rental?.price
  return (
    <Dialog title={receipt ? 'Return registered' : 'Rental details'} close={close}>
      {!rental &&
        (details.isError ? (
          <p role="alert" className="alert">
            {details.error.message}
          </p>
        ) : (
          <p role="status">Loading rental…</p>
        ))}
      {rental && (
        <>
          <div className="flex items-center justify-between gap-3">
            <h3 className="flex items-center gap-2 wrap-anywhere">
              {receipt && <CheckCircle2 className="text-emerald-600" />} {rental.bookingNumber}
            </h3>
            <Status value={rental.status} />
          </div>
          <dl>
            <dt>Vehicle</dt>
            <dd>
              <Vehicle category={rental.category} /> · {rental.registrationNumber}
            </dd>
            <dt>Customer ID</dt>
            <dd>{rental.customerPersonalId}</dd>
            <dt>Delivery</dt>
            <dd>
              {dateTime(rental.deliveryDate)} · {km(rental.deliveryOdometer)}
            </dd>
            {rental.status === 'Completed' && (
              <>
                <dt>Return</dt>
                <dd>
                  {dateTime(rental.returnDate)} · {km(rental.returnOdometer)}
                </dd>
              </>
            )}
          </dl>
          {price && (
            <div className="summary">
              <h3>Price breakdown</h3>
              <dl>
                <dt>Billable days</dt>
                <dd>{price.billableDays}</dd>
                <dt>Distance driven</dt>
                <dd>{km(price.distanceKm)}</dd>
                <dt>Daily charges</dt>
                <dd>{charge(price.dailyCharges)}</dd>
                <dt>Distance charges</dt>
                <dd>{charge(price.distanceCharges)}</dd>
              </dl>
              <div className="total">
                <span>Final rental price</span>
                {money(price.totalPrice)}
              </div>
            </div>
          )}
          <div className="actions">
            <button className="button" onClick={close}>
              Close
            </button>
            {rental.status === 'Active' && (
              <button className="button primary" onClick={() => returnCar(booking)}>
                Register return
              </button>
            )}
          </div>
        </>
      )}
    </Dialog>
  )
}
