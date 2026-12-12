import type { Scorecard } from './api/scorecard';

export const scorecard: Scorecard = {
  organizationName: 'Örnek Kurum A',
  quarter: { year: 2026, number: 4 },
  months: ['2026-07', '2026-08', '2026-09', '2026-10', '2026-11', '2026-12'],
};

export const answer = (status: number, body: unknown) => Promise.resolve(Response.json(body, { status }));
