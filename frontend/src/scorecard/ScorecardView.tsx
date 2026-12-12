import type { ReactNode } from 'react';
import type { Scorecard } from '../api/scorecard';
import styles from './ScorecardView.module.css';

const monthNames = [
  'Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran',
  'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık',
];

const monthName = (month: string) => monthNames[Number(month.slice(5)) - 1] ?? '';

/** Labels are sentence case; CSS writes them in capitals with the page's Turkish casing (i → İ). */
export function ScorecardView({ scorecard }: { scorecard: Scorecard }) {
  const currentMonth = monthName(scorecard.months.at(-1) ?? '');
  return (
    <Frame
      targetLabel={`Q${String(scorecard.quarter.number)} hedefi → gerçekleşen`}
      expensesLabel={`Gider dağılımı — ${currentMonth}`}
      figure={(empty, note) => (
        <>
          <p className={styles.figure}>{empty}</p>
          <p className={styles.note}>{note}</p>
        </>
      )}
      chart={
        <>
          <p className={styles.chartMessage}>Hedef ve tahsilat girildikçe grafik oluşur.</p>
          <ol className={styles.months}>
            {scorecard.months.map((month) => (
              <li key={month}>{monthName(month).slice(0, 3)}</li>
            ))}
          </ol>
        </>
      }
      list={(message) => <p className={styles.message}>{message}</p>}
    />
  );
}

/** The same layout with placeholders; period names are not known before the answer. */
export function ScorecardSkeleton() {
  const placeholder = (
    <>
      <div className={styles.skeletonLine} />
      <div className={styles.skeletonShort} />
    </>
  );
  return (
    <>
      <p role="status" className={styles.loading}>
        Karne yükleniyor…
      </p>
      <Frame
        targetLabel="Çeyrek hedefi → gerçekleşen"
        expensesLabel="Gider dağılımı"
        figure={() => placeholder}
        chart={
          <div className={styles.skeletonBars} aria-hidden="true">
            {[95, 95, 110, 120, 120, 130].map((height, index) => (
              <div key={index} style={{ height }} />
            ))}
          </div>
        }
        list={() => <div className={styles.message}>{placeholder}</div>}
      />
    </>
  );
}

interface FrameProps {
  targetLabel: string;
  expensesLabel: string;
  figure: (empty: string, note: string) => ReactNode;
  chart: ReactNode;
  list: (message: string) => ReactNode;
}

function Frame({ targetLabel, expensesLabel, figure, chart, list }: FrameProps) {
  return (
    <>
      <div>
        <h1 className={styles.title}>Çeyreğin durumu</h1>
        <p className={styles.subtitle}>Tüm tutarlar KDV hariç</p>
      </div>
      <div className={styles.cards}>
        <section className={styles.targetCard}>
          <h2 className={styles.label}>{targetLabel}</h2>
          {figure('— → —', 'Henüz hedef girilmedi')}
          <div className={styles.track} />
        </section>
        <section className={styles.card}>
          <h2 className={styles.label}>Açık teklif hattı</h2>
          {figure('—', 'Henüz teklif yok')}
        </section>
        <section className={styles.card}>
          <h2 className={styles.label}>Bu ay gelir − gider</h2>
          {figure('—', 'Henüz kayıt yok')}
        </section>
        <section className={styles.card}>
          <h2 className={styles.label}>Geciken tahsilat</h2>
          {figure('—', 'Geciken tahsilat yok')}
        </section>
      </div>
      <div className={styles.panels}>
        <section className={styles.panel}>
          <h2 className={styles.panelTitle}>Aylık hedef vs gerçekleşme — son 6 ay</h2>
          <div className={styles.chart}>{chart}</div>
          <div className={styles.legend}>
            <span className={styles.target}>Hedef</span>
            <span className={styles.actual}>Gerçekleşen</span>
          </div>
        </section>
        <div className={styles.side}>
          <section className={styles.panel}>
            <h2 className={styles.panelTitle}>Geciken tahsilatlar</h2>
            {list('Geciken tahsilat yok.')}
          </section>
          <section className={styles.panel}>
            <h2 className={styles.panelTitle}>{expensesLabel}</h2>
            {list('Bu ay gider kaydı yok.')}
          </section>
        </div>
      </div>
    </>
  );
}
