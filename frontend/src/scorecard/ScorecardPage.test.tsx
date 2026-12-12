import { act, fireEvent, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { answer, scorecard } from '../test-data';
import { ScorecardPage } from './ScorecardPage';

const stubFetch = (...answers: (() => Promise<Response>)[]) => {
  const fetch = vi.fn<(input: string, init: RequestInit) => Promise<Response>>();
  answers.forEach((next) => fetch.mockImplementationOnce(next));
  vi.stubGlobal('fetch', fetch);
  return fetch;
};

/** A server that never answers: the request ends only when the page gives up on it. */
const silence = (_: string, init: RequestInit) =>
  new Promise<Response>((_resolve, reject) => {
    init.signal?.addEventListener('abort', () => {
      reject(new Error('aborted'));
    });
  });

afterEach(() => {
  vi.useRealTimers();
});

describe('ScorecardPage', () => {
  it('announces loading and shows no organization or figure meanwhile', () => {
    vi.stubGlobal('fetch', vi.fn(silence));
    render(<ScorecardPage />);

    expect(screen.getByRole('status')).toHaveTextContent('Karne yükleniyor…');
    expect(screen.getByRole('heading', { name: 'Çeyreğin durumu' })).toBeVisible();
    expect(screen.queryByText('—')).not.toBeInTheDocument();
  });

  it('shows the organization by name and the quarter in the title', async () => {
    stubFetch(() => answer(200, scorecard));
    render(<ScorecardPage />);

    expect(await screen.findByText('Örnek Kurum A')).toBeVisible();
    expect(screen.getByRole('banner')).toHaveTextContent('Karne — 2026 Q4');
    await waitFor(() => {
      expect(screen.getByRole('status')).toBeEmptyDOMElement();
    });
  });

  it('shows the error without technical details and loads again on request', async () => {
    const fetch = stubFetch(
      () => answer(500, { title: 'Npgsql failed', code: 'unexpected_error' }),
      () => answer(200, scorecard),
    );
    render(<ScorecardPage />);

    expect((await screen.findByRole('alert')).textContent).toBe(
      'Karne yüklenemediBir sorun oluştu. Bağlantınızı kontrol edip yeniden deneyin.Tekrar dene',
    );
    expect(document.body).not.toHaveTextContent(/Npgsql|unexpected_error|500/);

    await userEvent.click(screen.getByRole('button', { name: 'Tekrar dene' }));

    expect(await screen.findByText('Örnek Kurum A')).toBeVisible();
    expect(screen.queryByRole('alert')).not.toBeInTheDocument();
    expect(screen.getByRole('main')).toHaveFocus();
    expect(fetch).toHaveBeenCalledTimes(2);
  });

  it('shows the error when the server cannot be reached', async () => {
    stubFetch(() => Promise.reject(new TypeError('Failed to fetch')));
    render(<ScorecardPage />);

    expect(await screen.findByRole('alert')).toHaveTextContent('Karne yüklenemedi');
  });

  it('gives up after 10 seconds without an answer, not before', async () => {
    vi.useFakeTimers();
    vi.stubGlobal('fetch', vi.fn(silence));
    render(<ScorecardPage />);

    const announcer = screen.getByRole('status');
    await act(() => vi.advanceTimersByTimeAsync(9_999));
    expect(announcer).toHaveTextContent('Karne yükleniyor…');

    await act(() => vi.advanceTimersByTimeAsync(1));
    expect(screen.getByRole('alert')).toHaveTextContent('Karne yüklenemedi');
    expect(announcer).toBeEmptyDOMElement();

    // The same element gets the text again: screen readers announce a change in a region they already know.
    fireEvent.click(screen.getByRole('button', { name: 'Tekrar dene' }));
    expect(screen.getByRole('status')).toBe(announcer);
    expect(announcer).toHaveTextContent('Karne yükleniyor…');
  });

  it('shows no access, without the reason and without a retry, when there is no organization', async () => {
    stubFetch(() => answer(403, { title: 'No organization is available.', code: 'organization_unavailable' }));
    render(<ScorecardPage />);

    expect((await screen.findByRole('alert')).textContent).toBe(
      'Bu sayfayı görüntüleyemiyorsunuzErişim için yöneticinize başvurun.',
    );
    expect(document.body).not.toHaveTextContent(/organization|403/);
    expect(screen.queryByRole('button', { name: 'Tekrar dene' })).not.toBeInTheDocument();
    expect(screen.queryByRole('heading', { name: 'Çeyreğin durumu' })).not.toBeInTheDocument();
  });
});
