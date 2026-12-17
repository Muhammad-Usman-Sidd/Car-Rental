import type { ReactNode } from 'react'

export function Field({ label, error, children }: { label: string; error?: string; children: ReactNode }) {
  return (
    <label className="field">
      {label}
      {children}
      {error && <small role="alert">{error}</small>}
    </label>
  )
}

export function FormActions({
  close,
  busy,
  error,
  label,
  disabled,
}: {
  close: () => void
  busy: boolean
  error: Error | null
  label: string
  disabled?: boolean
}) {
  return (
    <>
      {error && (
        <div className="alert" role="alert">
          {error.message}
        </div>
      )}
      <div className="actions">
        <button type="button" className="button" onClick={close} disabled={busy}>
          Cancel
        </button>
        <button className="button primary" disabled={disabled || busy}>
          {busy ? 'Saving…' : label}
        </button>
      </div>
    </>
  )
}
