import { useEffect } from 'react';
import { ScorecardPage } from './scorecard/ScorecardPage';

/** The scorecard is the only page yet; any other address leads to it. */
export function App() {
  useEffect(() => {
    if (window.location.pathname !== '/') {
      window.history.replaceState(null, '', '/');
    }
  }, []);

  return <ScorecardPage />;
}
