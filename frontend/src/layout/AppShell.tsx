import { type KeyboardEvent, type ReactNode, useRef, useState } from 'react';
import { MenuIcon } from '../icons';
import styles from './AppShell.module.css';
import { NavMenu } from './NavMenu';

interface Props {
  title: string;
  /** Under the menu; nothing is shown until the organization is known. */
  organization?: ReactNode;
  children: ReactNode;
}

export const MAIN_ID = 'icerik';

export function AppShell({ title, organization, children }: Props) {
  // Only the phone layout hides the menu; on the desktop it is always there and the button is not.
  const [menuOpen, setMenuOpen] = useState(false);
  const menuButton = useRef<HTMLButtonElement>(null);

  const closeOnEscape = (event: KeyboardEvent) => {
    if (event.key === 'Escape' && menuOpen) {
      setMenuOpen(false);
      menuButton.current?.focus();
    }
  };

  return (
    <div className={styles.shell}>
      <div className={styles.sidebar} onKeyDown={closeOnEscape}>
        <div className={styles.brand}>
          <span className={styles.logo}>
            ŞİRKET <span className={styles.logoAccent}>KARNESİ</span>
          </span>
          <button
            ref={menuButton}
            type="button"
            className={styles.menuButton}
            aria-label={menuOpen ? 'Menüyü kapat' : 'Menüyü aç'}
            aria-expanded={menuOpen}
            aria-controls="ana-menu"
            onClick={() => {
              setMenuOpen(!menuOpen);
            }}
          >
            <MenuIcon size={24} />
          </button>
        </div>
        <div id="ana-menu" className={menuOpen ? styles.menuOpen : styles.menu}>
          <NavMenu />
          <div className={styles.footer}>
            <div>Şirket Karnesi v1.0</div>
            {organization}
          </div>
        </div>
      </div>
      <div className={styles.page}>
        <header className={styles.header}>{title}</header>
        <main id={MAIN_ID} tabIndex={-1} className={styles.main}>
          {children}
        </main>
      </div>
    </div>
  );
}
