import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import { NavMenu } from './NavMenu';

describe('NavMenu', () => {
  it('lists the screens in the order of the design', () => {
    render(<NavMenu />);

    expect(screen.getAllByRole('listitem').map((item) => item.textContent)).toEqual([
      'Karne',
      'Teklif HattıYakında',
      'İşler ve GelirYakında',
      'GiderlerYakında',
      'HedeflerYakında',
      'AyarlarYakında',
    ]);
  });

  it('opens only Karne: the others take neither focus nor a click', async () => {
    const user = userEvent.setup();
    render(<NavMenu />);

    expect(screen.getAllByRole('link').map((link) => link.textContent)).toEqual(['Karne']);
    expect(screen.queryByRole('button')).not.toBeInTheDocument();

    await user.tab();
    expect(screen.getByRole('link', { name: 'Karne' })).toHaveFocus();
    await user.tab();
    expect(document.body).toHaveFocus();

    const address = window.location.href;
    await user.click(screen.getByText('Teklif Hattı'));
    expect(window.location.href).toBe(address);
  });
});
