import { useEffect, useState } from 'react'
import { CalendarDays, CarFront, CheckCircle2, CornerDownLeft, KeyRound, Plus, X } from 'lucide-react'
import { useRentals } from '../features/rentals/hooks/useRentals'
import { RentalTable } from '../features/rentals/components/RentalTable'
import { DeliveryForm } from '../features/rentals/components/DeliveryForm'
import { ReturnForm } from '../features/rentals/components/ReturnForm'
import { RentalDetails } from '../features/rentals/components/RentalDetails'
import type { Rental } from '../features/rentals/types/rental'

type Panel =
  | { kind: 'delivery' }
  | { kind: 'return'; booking?: string }
  | { kind: 'details'; booking: string }
  | { kind: 'receipt'; rental: Rental }

const today = new Intl.DateTimeFormat('en-GB', { dateStyle: 'full' })

export function Dashboard() {
  const { data: rentals, isPending, isError, refetch } = useRentals()
  const [panel, setPanel] = useState<Panel | null>(null)
  const [message, setMessage] = useState('')
  const active = rentals?.filter((r) => r.status === 'Active')
  const completedCount = rentals?.filter((r) => r.status === 'Completed').length
  const stats = [
    { label: 'Total rentals', count: rentals?.length, Icon: CarFront, theme: 'violet' },
    { label: 'Active rentals', count: active?.length, Icon: KeyRound, theme: 'blue' },
    { label: 'Completed rentals', count: completedCount, Icon: CheckCircle2, theme: 'green' },
  ]

  const close = () => setPanel(null)
  const openDelivery = () => setPanel({ kind: 'delivery' })
  const openReturn = (booking?: string) => setPanel({ kind: 'return', booking })

  function onDelivered(rental: Rental) {
    close()
    setMessage('Delivery registered for ' + rental.bookingNumber)
  }

  useEffect(() => {
    if (!message) return
    const id = setTimeout(() => setMessage(''), 5000)
    return () => clearTimeout(id)
  }, [message])

  return (
    <>
      <header>
        <div className="wrap flex items-center justify-between h-full">
          <div className="brand">
            <img src="/fleet.svg" width="36" alt="" />
            Fleetdesk
          </div>
          <span className="hidden sm:flex items-center gap-2 text-slate-600">
            <CalendarDays size={17} />
            {today.format(new Date())}
          </span>
        </div>
      </header>
      <main className="wrap">
        <div className="page-heading">
          <h1>Rental dashboard</h1>
          <div className="flex gap-3">
            <button className="button" onClick={() => openReturn()} disabled={!rentals}>
              <CornerDownLeft />
              Register return
            </button>
            <button className="button primary" onClick={openDelivery}>
              <Plus />
              Register delivery
            </button>
          </div>
        </div>
        <div className="stats">
          {stats.map(({ label, count, Icon, theme }) => (
            <div key={label} className="panel stat">
              <div>
                <span>{label}</span>
                <strong>{count ?? '—'}</strong>
              </div>
              <div className={'symbol ' + theme}>
                <Icon />
              </div>
            </div>
          ))}
        </div>
        {isError && (
          <div role="alert" className="alert">
            Couldn’t load the latest rentals.{' '}
            <button onClick={() => refetch()} className="underline">
              Try again
            </button>
          </div>
        )}
        {isPending && (
          <div role="status" className="panel empty">
            Loading rentals…
          </div>
        )}
        {rentals && (
          <RentalTable
            rentals={rentals}
            open={(booking) => setPanel({ kind: 'details', booking })}
            deliver={openDelivery}
          />
        )}
      </main>
      {message && (
        <div role="status" className="toast">
          <CheckCircle2 size={19} />
          {message}
          <button aria-label="Dismiss" onClick={() => setMessage('')}>
            <X size={17} />
          </button>
        </div>
      )}
      {panel?.kind === 'delivery' && <DeliveryForm close={close} saved={onDelivered} />}
      {panel?.kind === 'return' && (
        <ReturnForm
          rentals={active ?? []}
          initial={panel.booking}
          saved={(rental) => setPanel({ kind: 'receipt', rental })}
          close={close}
        />
      )}
      {(panel?.kind === 'details' || panel?.kind === 'receipt') && (
        <RentalDetails
          booking={panel.kind === 'details' ? panel.booking : panel.rental.bookingNumber}
          receipt={panel.kind === 'receipt' ? panel.rental : undefined}
          close={close}
          returnCar={openReturn}
        />
      )}
    </>
  )
}
