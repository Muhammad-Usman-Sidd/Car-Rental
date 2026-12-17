import { categoryName } from '../../../lib/format'
import type { Rental } from '../types/rental'

export function Status({ value }: { value: Rental['status'] }) {
  return <span className={'badge ' + value}>{value}</span>
}

export function Vehicle({ category }: { category: string }) {
  const estate = category === 'EstateCar'
  const truck = category === 'Truck'
  return (
    <span className="inline-flex items-center gap-2.5 align-middle">
      <svg width="44" height="24" viewBox="0 0 64 32" aria-hidden="true">
        <ellipse cx="32" cy="28" rx="29" ry="2" fill="#e6ebf3" />
        {truck ? (
          <>
            <rect x="3" y="2" width="37" height="20" rx="2" fill="#c1ccda" />
            <path d="M6 5h31v14H6z" fill="#e0e6ef" />
            <path d="M42 9h10l8 10v6H42z" fill="#64748b" />
            <path d="M45 11h6l5 7H45z" fill="#25334c" />
            <path d="M3 22h57v3H3z" fill="#495971" />
          </>
        ) : (
          <g transform={estate ? '' : 'translate(6 0) scale(.84 1)'}>
            <path
              d={estate ? 'M2 23V12l2-5h30l13 8 11 2q4 1 4 8H3z' : 'M4 25V14l5-8h25l14 9 10 2q4 1 4 8z'}
              fill={estate ? '#798aa3' : '#5084dc'}
            />
            <path d="M8 14l3-6h10v6zm16 0V8h9l10 6z" fill="#253753" />
            <path d="M5 21h55v4H5z" fill="#24324b" opacity=".27" />
            <path d="M55 18h5v2h-5z" fill="white" />
            <path d="M4 16h4v4H4z" fill="#ec695c" />
          </g>
        )}
        {[truck ? 14 : 16, truck ? 51 : 48].map((x) => (
          <g key={x}>
            <circle cx={x} cy="24" r="5.4" fill="#26354a" />
            <circle cx={x} cy="24" r="2.6" fill="#bdc9da" />
          </g>
        ))}
      </svg>
      {categoryName(category)}
    </span>
  )
}
