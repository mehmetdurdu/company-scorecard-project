import { render, screen } from '@testing-library/react';
import { expect, it, vi } from 'vitest';
import { App } from './App';
import { answer, scorecard } from './test-data';

it('opens the scorecard for an unknown address', async () => {
  window.history.replaceState(null, '', '/bilinmeyen/sayfa');
  vi.stubGlobal('fetch', vi.fn(() => answer(200, scorecard)));

  render(<App />);

  expect(await screen.findByText(scorecard.organizationName)).toBeVisible();
  expect(screen.getByRole('heading', { name: 'Çeyreğin durumu' })).toBeVisible();
  expect(window.location.pathname).toBe('/');
});
