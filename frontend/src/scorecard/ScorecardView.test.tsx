import { render, screen, within } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { scorecard } from '../test-data';
import { ScorecardView } from './ScorecardView';

const region = (heading: string) => {
  const section = screen.getByRole('heading', { name: heading }).closest('section');
  if (!section) throw new Error(`no section around ${heading}`);
  return within(section);
};

describe('ScorecardView', () => {
  it('shows the cards, the chart and the lists in the order of the design', () => {
    render(<ScorecardView scorecard={scorecard} />);

    expect(screen.getAllByRole('heading').map((h) => h.textContent)).toEqual([
      'Çeyreğin durumu',
      'Q4 hedefi → gerçekleşen',
      'Açık teklif hattı',
      'Bu ay gelir − gider',
      'Geciken tahsilat',
      'Aylık hedef vs gerçekleşme — son 6 ay',
      'Geciken tahsilatlar',
      'Gider dağılımı — Aralık',
    ]);
    expect(screen.getByText('Tüm tutarlar KDV hariç')).toBeVisible();
  });

  it.each([
    ['Q4 hedefi → gerçekleşen', '— → —', 'Henüz hedef girilmedi'],
    ['Açık teklif hattı', '—', 'Henüz teklif yok'],
    ['Bu ay gelir − gider', '—', 'Henüz kayıt yok'],
    ['Geciken tahsilat', '—', 'Geciken tahsilat yok'],
  ])('%s has a dash and a reason instead of a figure', (heading, figure, note) => {
    render(<ScorecardView scorecard={scorecard} />);

    expect(region(heading).getByText(figure)).toBeVisible();
    expect(region(heading).getByText(note)).toBeVisible();
  });

  it('shows no amount anywhere: the only digits are the quarter and "6 ay"', () => {
    const { container } = render(<ScorecardView scorecard={scorecard} />);

    expect(container.textContent).not.toContain('₺');
    expect(container.textContent.match(/\d+/g)).toEqual(['4', '6']);
  });

  it('names the months across a year boundary and the empty chart and lists', () => {
    render(
      <ScorecardView
        scorecard={{
          ...scorecard,
          quarter: { year: 2027, number: 1 },
          months: ['2026-09', '2026-10', '2026-11', '2026-12', '2027-01', '2027-02'],
        }}
      />,
    );

    expect(screen.getAllByRole('listitem').map((m) => m.textContent)).toEqual(['Eyl', 'Eki', 'Kas', 'Ara', 'Oca', 'Şub']);
    expect(screen.getByText('Hedef ve tahsilat girildikçe grafik oluşur.')).toBeVisible();
    expect(region('Geciken tahsilatlar').getByText('Geciken tahsilat yok.')).toBeVisible();
    expect(region('Gider dağılımı — Şubat').getByText('Bu ay gider kaydı yok.')).toBeVisible();
  });
});
