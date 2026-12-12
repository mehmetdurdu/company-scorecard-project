import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import { AppShell } from './AppShell';

it('puts the status into its region after the region is on the page, on the first load too', () => {
  const observer = new MutationObserver(() => undefined);
  observer.observe(document.body, { childList: true, characterData: true, subtree: true });

  render(
    <AppShell title="Karne" status="Karne yükleniyor…">
      içerik
    </AppShell>,
  );

  const region = screen.getByRole('status');
  expect(region).toHaveTextContent('Karne yükleniyor…');
  expect(observer.takeRecords().map((record) => record.target)).toContain(region);
  observer.disconnect();
});

/** Which layout shows the button is CSS (max-width: 760px); the 390 px layout itself is checked in VERIFY. */
describe('AppShell menu', () => {
  it('opens and closes with the button', async () => {
    const user = userEvent.setup();
    render(<AppShell title="Karne">içerik</AppShell>);

    const open = screen.getByRole('button', { name: 'Menüyü aç' });
    expect(open).toHaveAttribute('aria-expanded', 'false');
    await user.click(open);
    await user.click(screen.getByRole('button', { name: 'Menüyü kapat', expanded: true }));

    expect(screen.getByRole('button', { name: 'Menüyü aç', expanded: false })).toBeVisible();
  });

  it('opens with the keyboard, closes with Escape and returns the focus to the button', async () => {
    const user = userEvent.setup();
    render(<AppShell title="Karne">içerik</AppShell>);

    await user.tab();
    await user.keyboard('{Enter}');
    expect(screen.getByRole('button', { name: 'Menüyü kapat', expanded: true })).toHaveFocus();
    await user.tab();
    expect(screen.getByRole('link', { name: 'Karne' })).toHaveFocus();
    await user.keyboard('{Escape}');

    expect(screen.getByRole('button', { name: 'Menüyü aç', expanded: false })).toHaveFocus();
  });

  it.each(['Teklif Hattı', 'Sayfadaki düğme'])('closes with Escape after a click on "%s" took the focus away', async (text) => {
    const user = userEvent.setup();
    render(
      <AppShell title="Karne">
        <button type="button">Sayfadaki düğme</button>
      </AppShell>,
    );

    await user.click(screen.getByRole('button', { name: 'Menüyü aç' }));
    await user.click(screen.getByText(text));
    await user.keyboard('{Escape}');

    expect(screen.getByRole('button', { name: 'Menüyü aç', expanded: false })).toHaveFocus();
  });

  it('leaves the focus alone on Escape while the menu is closed', async () => {
    const user = userEvent.setup();
    render(
      <AppShell title="Karne">
        <button type="button">Sayfadaki düğme</button>
      </AppShell>,
    );

    await user.click(screen.getByRole('button', { name: 'Sayfadaki düğme' }));
    await user.keyboard('{Escape}');

    expect(screen.getByRole('button', { name: 'Sayfadaki düğme' })).toHaveFocus();
  });
});
