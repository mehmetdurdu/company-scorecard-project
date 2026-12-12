import { type ReactNode, useEffect, useRef, useState } from 'react';
import { MenuIcon } from '../icons';
import styles from './AppShell.module.css';
import { NavMenu } from './NavMenu';

interface Props {
  title: string;
  /** Under the menu; nothing is shown until the organization is known. */
  organization?: ReactNode;
  /** Announced to screen readers; its region stays in the page, because only changes in it are read out. */
  status?: string;
  children: ReactNode;
}

export const MAIN_ID = 'icerik';

export function AppShell({ title, organization, status, children }: Props) {
  // Only the phone layout hides the menu; on the desktop it is always there and the button is not.
  const [menuOpen, setMenuOpen] = useState(false);
  const menuButton = useRef<HTMLButtonElement>(null);
  const statusRegion = useRef<HTMLParagraphElement>(null);

  // Not rendered as a child: the region would then arrive with its text on the first load.
  useEffect(() => {
    if (statusRegion.current) {
      statusRegion.current.textContent = status ?? '';
    }
  }, [status]);

  // On the document: the focus may be anywhere, or nowhere after a click on plain text.
  useEffect(() => {
    if (!menuOpen) {
      return;
    }
    const closeOnEscape = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        setMenuOpen(false);
        menuButton.current?.focus();
      }
    };
    document.addEventListener('keydown', closeOnEscape);
    return () => {
      document.removeEventListener('keydown', closeOnEscape);
    };
  }, [menuOpen]);

  return (
    <div className={styles.shell}>
      <div className={styles.sidebar}>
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
          <p ref={statusRegion} role="status" className={styles.status} />
          {children}
        </main>
      </div>
    </div>
  );
}
