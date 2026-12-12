export interface Scorecard {
  organizationName: string;
  quarter: { year: number; number: number };
  /** "YYYY-MM", oldest first. */
  months: string[];
}

export type ScorecardResult = { kind: 'ready'; scorecard: Scorecard } | { kind: 'forbidden' };

export const TIMEOUT_MS = 10_000;

/** Rejects on any failure, and when the answer is not complete within the time limit. */
export async function fetchScorecard(signal: AbortSignal): Promise<ScorecardResult> {
  const timeout = new AbortController();
  const timer = setTimeout(() => {
    timeout.abort();
  }, TIMEOUT_MS);
  try {
    const response = await fetch('/api/scorecard', { signal: AbortSignal.any([signal, timeout.signal]) });
    if (response.status === 403) {
      return { kind: 'forbidden' };
    }
    if (!response.ok) {
      throw new Error(`Scorecard request failed: ${String(response.status)}`);
    }
    return { kind: 'ready', scorecard: (await response.json()) as Scorecard };
  } finally {
    clearTimeout(timer);
  }
}
