const currency = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' })
const charges = new Intl.NumberFormat('en-US', {
  style: 'currency',
  currency: 'USD',
  maximumFractionDigits: 5,
})
const date = new Intl.DateTimeFormat('en-GB', { day: 'numeric', month: 'short', year: 'numeric' })
const time = new Intl.DateTimeFormat('en-GB', { hour: '2-digit', minute: '2-digit' })

export const money = currency.format
export const charge = charges.format
export const formatDate = (iso: string) => date.format(new Date(iso))
export const dateTime = (iso: string) => formatDate(iso) + ' · ' + time.format(new Date(iso))
export const km = (n: number) => n.toLocaleString('en-US') + ' km'
export const categoryName = (value: string) =>
  value.replace(/([a-z])([A-Z])/g, (_, a: string, b: string) => a + ' ' + b.toLowerCase())

export function localNow() {
  const now = new Date()
  return new Date(now.getTime() - now.getTimezoneOffset() * 60000).toISOString().slice(0, 16)
}
