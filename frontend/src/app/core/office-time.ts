// This app uses Cairo office wall-clock times (without a UTC offset) for bookings.
export const officeTimeZone = 'Africa/Cairo';

export function officeNow(): string {
  const parts = new Intl.DateTimeFormat('en-GB', {
    timeZone: officeTimeZone, year: 'numeric', month: '2-digit', day: '2-digit',
    hour: '2-digit', minute: '2-digit', second: '2-digit', hourCycle: 'h23'
  }).formatToParts(new Date());
  const get = (name: Intl.DateTimeFormatPartTypes) => parts.find(part => part.type === name)?.value ?? '';
  return get('year') + '-' + get('month') + '-' + get('day') + 'T' +
    get('hour') + ':' + get('minute') + ':' + get('second');
}
