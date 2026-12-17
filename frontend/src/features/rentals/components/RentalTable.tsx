import { useState } from 'react'
import { CarFront, ChevronDown, ChevronLeft, ChevronRight, ListFilter, Search } from 'lucide-react'
import { formatDate, money } from '../../../lib/format'
import type { Rental } from '../types/rental'
import { Vehicle, Status } from './Vehicle'

const pageSize = 8

export function RentalTable({
  rentals,
  open,
  deliver,
}: {
  rentals: Rental[]
  open: (booking: string) => void
  deliver: () => void
}) {
  const [term, setTerm] = useState('')
  const [status, setStatus] = useState('')
  const [page, setPage] = useState(0)
  const query = term.toLowerCase().trim()
  const matches = rentals.filter((rental) => {
    if (status && rental.status !== status) return false
    return (
      rental.bookingNumber.toLowerCase().includes(query) ||
      rental.registrationNumber.toLowerCase().includes(query)
    )
  })
  const lastPage = Math.max(0, Math.ceil(matches.length / pageSize) - 1)
  const current = Math.min(page, lastPage)
  const start = current * pageSize
  const visibleRentals = matches.slice(start, start + pageSize)

  return (
    <section className="panel records">
      <div className="toolbar">
        <h2>Rental records</h2>
        <div className="flex gap-3">
          <label className="search">
            <Search size={17} />
            <input
              type="search"
              aria-label="Search by booking or registration"
              placeholder="Search rentals"
              value={term}
              onChange={(e) => {
                setTerm(e.target.value)
                setPage(0)
              }}
            />
          </label>
          <label className="filter">
            <ListFilter size={17} />
            <select
              aria-label="Filter by status"
              value={status}
              onChange={(e) => {
                setStatus(e.target.value)
                setPage(0)
              }}
            >
              <option value="">All statuses</option>
              <option>Active</option>
              <option>Completed</option>
            </select>
            <ChevronDown size={15} />
          </label>
        </div>
      </div>
      {matches.length ? (
        <>
          <div className="overflow-x-auto">
            <table>
              <thead>
                <tr>
                  <th>Booking no.</th>
                  <th>Registration</th>
                  <th>Vehicle category</th>
                  <th>Delivery date</th>
                  <th>Status</th>
                  <th className="text-right">Final price</th>
                  <th>
                    <span className="sr-only">Details</span>
                  </th>
                </tr>
              </thead>
              <tbody>
                {visibleRentals.map((r) => (
                  <tr key={r.bookingNumber} onClick={() => open(r.bookingNumber)}>
                    <td>
                      <button className="booking" aria-label={'Details for ' + r.bookingNumber}>
                        {r.bookingNumber}
                      </button>
                    </td>
                    <td>{r.registrationNumber}</td>
                    <td>
                      <Vehicle category={r.category} />
                    </td>
                    <td>{formatDate(r.deliveryDate)}</td>
                    <td>
                      <Status value={r.status} />
                    </td>
                    <td className="text-right font-semibold">
                      {r.price ? money(r.price.totalPrice) : <span className="text-slate-400">—</span>}
                    </td>
                    <td>
                      <ChevronRight className="text-slate-400" size={17} />
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <footer>
            Showing {start + 1}–{start + visibleRentals.length} of {matches.length} rentals
            <div className="flex items-center gap-2">
              <button
                className="icon-button"
                aria-label="Previous page"
                disabled={!current}
                onClick={() => setPage(current - 1)}
              >
                <ChevronLeft />
              </button>
              {current + 1} / {lastPage + 1}
              <button
                className="icon-button"
                aria-label="Next page"
                disabled={current === lastPage}
                onClick={() => setPage(current + 1)}
              >
                <ChevronRight />
              </button>
            </div>
          </footer>
        </>
      ) : (
        <div className="empty">
          <CarFront size={36} />
          <h3>{rentals.length ? 'No matching rentals' : 'No rentals yet'}</h3>
          {rentals.length ? (
            <button
              onClick={() => {
                setTerm('')
                setStatus('')
                setPage(0)
              }}
            >
              Clear filters
            </button>
          ) : (
            <button onClick={deliver}>Register your first delivery</button>
          )}
        </div>
      )}
    </section>
  )
}
