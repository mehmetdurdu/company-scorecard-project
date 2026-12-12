import { useEffect, useState } from 'react';
import { fetchScorecard, type ScorecardResult } from '../api/scorecard';
import { AppShell, MAIN_ID } from '../layout/AppShell';
import { ScorecardSkeleton, ScorecardView } from './ScorecardView';
import { LoadError, NoAccess } from './StatusPanel';

type State = { kind: 'loading' } | { kind: 'failed' } | ScorecardResult;

export function ScorecardPage() {
  const [state, setState] = useState<State>({ kind: 'loading' });
  const [attempt, setAttempt] = useState(0);

  useEffect(() => {
    const leaving = new AbortController();
    fetchScorecard(leaving.signal)
      .catch((): State => ({ kind: 'failed' }))
      .then((next) => {
        if (!leaving.signal.aborted) {
          setState(next);
        }
      })
      .catch(() => undefined);
    return () => {
      leaving.abort();
    };
  }, [attempt]);

  const retry = () => {
    setState({ kind: 'loading' });
    setAttempt(attempt + 1);
    // The button disappears with the error; keep the keyboard user in the page content.
    document.getElementById(MAIN_ID)?.focus();
  };

  switch (state.kind) {
    case 'loading':
      return (
        <AppShell title="Karne" status="Karne yükleniyor…">
          <ScorecardSkeleton />
        </AppShell>
      );
    case 'failed':
      return (
        <AppShell title="Karne">
          <LoadError onRetry={retry} />
        </AppShell>
      );
    case 'forbidden':
      return (
        <AppShell title="Karne">
          <NoAccess />
        </AppShell>
      );
    case 'ready': {
      const { organizationName, quarter } = state.scorecard;
      return (
        <AppShell
          title={`Karne — ${String(quarter.year)} Q${String(quarter.number)}`}
          organization={<div>{organizationName}</div>}
        >
          <ScorecardView scorecard={state.scorecard} />
        </AppShell>
      );
    }
  }
}
