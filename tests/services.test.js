'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const services = require('../services');

test('inferTagAndColor detects Birthday and standard categories', () => {
  assert.deepEqual(services.inferTagAndColor('Ultah Budi'), { tag: 'Birthday', color: '#ec4899' });
  assert.deepEqual(services.inferTagAndColor('Ulang Tahun Ibu'), { tag: 'Birthday', color: '#ec4899' });
  assert.deepEqual(services.inferTagAndColor('HBD Sarah!'), { tag: 'Birthday', color: '#ec4899' });
  assert.deepEqual(services.inferTagAndColor('Milad ke-25'), { tag: 'Birthday', color: '#ec4899' });
  assert.deepEqual(services.inferTagAndColor('Team Sprint Meeting'), { tag: 'Work', color: '#16a765' });
  assert.deepEqual(services.inferTagAndColor('Kuliah Algoritma'), { tag: 'Study', color: '#4986e7' });
  assert.deepEqual(services.inferTagAndColor('Random Reminder'), { tag: 'Calendar', color: '#38bdf8' });
});

test('expandRruleInstances handles DAILY, WEEKLY, MONTHLY, and YEARLY', () => {
  const winStart = new Date(2027, 0, 1, 0, 0, 0).getTime();
  const winEnd = new Date(2027, 0, 31, 23, 59, 59).getTime();
  const dur = 3600000;

  // DAILY interval 10 from Jan 1 -> Jan 1, 11, 21, 31 (4 occurrences)
  const daily = services.expandRruleInstances(new Date(2027, 0, 1, 9, 0, 0), dur, 'FREQ=DAILY;INTERVAL=10', new Set(), winStart, winEnd);
  assert.equal(daily.length, 4);

  // WEEKLY on MO from Jan 4 -> Jan 4, 11, 18, 25 (4 occurrences)
  const weekly = services.expandRruleInstances(new Date(2027, 0, 4, 10, 0, 0), dur, 'FREQ=WEEKLY;BYDAY=MO', new Set(), winStart, winEnd);
  assert.equal(weekly.length, 4);

  // MONTHLY on 15th -> Jan 15, 2027 (1 occurrence)
  const monthly = services.expandRruleInstances(new Date(2026, 10, 15, 8, 0, 0), dur, 'FREQ=MONTHLY', new Set(), winStart, winEnd);
  assert.equal(monthly.length, 1);
  assert.equal(new Date(monthly[0].startMs).getDate(), 15);

  // YEARLY on Jan 21 -> Jan 21, 2027 (1 occurrence)
  const yearly = services.expandRruleInstances(new Date(2000, 0, 21, 0, 0, 0), 86400000, 'FREQ=YEARLY', new Set(), winStart, winEnd);
  assert.equal(yearly.length, 1);
  assert.equal(new Date(yearly[0].startMs).getMonth(), 0);
  assert.equal(new Date(yearly[0].startMs).getDate(), 21);
});

test('parseIcs parses YEARLY allDay RRULE, skips CANCELLED, and respects EXDATE', () => {
  const now = new Date();
  const y = now.getFullYear();
  const m = String(now.getMonth() + 1).padStart(2, '0');
  const d = String(now.getDate()).padStart(2, '0');
  const todayStamp = `${y}${m}${d}`;

  const tmr = new Date(now.getTime() + 2 * 86400000);
  const tmrPastStamp = `2020${String(tmr.getMonth() + 1).padStart(2, '0')}${String(tmr.getDate()).padStart(2, '0')}`;
  const tmrEnd = new Date(tmr.getTime() + 86400000);
  const tmrEndPastStamp = `2020${String(tmrEnd.getMonth() + 1).padStart(2, '0')}${String(tmrEnd.getDate()).padStart(2, '0')}`;

  const ics = [
    'BEGIN:VCALENDAR',
    'BEGIN:VEVENT',
    `DTSTART;VALUE=DATE:${tmrPastStamp}`,
    `DTEND;VALUE=DATE:${tmrEndPastStamp}`,
    'RRULE:FREQ=YEARLY',
    'SUMMARY:Birthday Party',
    'END:VEVENT',
    'BEGIN:VEVENT',
    `DTSTART;VALUE=DATE:${todayStamp}`,
    'RRULE:FREQ=DAILY',
    `EXDATE;VALUE=DATE:${todayStamp}`,
    'SUMMARY:Excluded Today',
    'END:VEVENT',
    'BEGIN:VEVENT',
    `DTSTART:${todayStamp}T120000`,
    'STATUS:CANCELLED',
    'SUMMARY:Cancelled Event',
    'END:VEVENT',
    'END:VCALENDAR'
  ].join('\r\n');

  const events = services.parseIcs(ics);
  const bday = events.find(e => e.title === 'Birthday Party');
  assert.ok(bday, 'Expected YEARLY Birthday Party event to be expanded');
  assert.equal(bday.tag, 'Birthday');
  assert.equal(bday.allDay, true);

  assert.equal(events.some(e => e.title === 'Cancelled Event'), false);
  const excludedToday = events.filter(e => {
    if (e.title !== 'Excluded Today') return false;
    const dt = new Date(e.startMs);
    return dt.getFullYear() === now.getFullYear() && dt.getMonth() === now.getMonth() && dt.getDate() === now.getDate();
  });
  assert.equal(excludedToday.length, 0);
});
