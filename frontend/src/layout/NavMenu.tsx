import { ExpensesIcon, JobsIcon, PipelineIcon, ScorecardIcon, SettingsIcon, TargetsIcon } from '../icons';
import styles from './NavMenu.module.css';

const upcoming = [
  { name: 'Teklif Hattı', Icon: PipelineIcon },
  { name: 'İşler ve Gelir', Icon: JobsIcon },
  { name: 'Giderler', Icon: ExpensesIcon },
  { name: 'Hedefler', Icon: TargetsIcon },
  { name: 'Ayarlar', Icon: SettingsIcon },
];

/** Screens that do not exist yet are plain text, so neither a click nor the keyboard reaches them. */
export function NavMenu() {
  return (
    <nav aria-label="Ana menü">
      <ul className={styles.list}>
        <li>
          <a href="/" aria-current="page" className={styles.current}>
            <ScorecardIcon />
            Karne
          </a>
        </li>
        {upcoming.map(({ name, Icon }) => (
          <li key={name} className={styles.upcoming}>
            <Icon />
            <span className={styles.name}>{name}</span>
            <span className={styles.soon}>Yakında</span>
          </li>
        ))}
      </ul>
    </nav>
  );
}
