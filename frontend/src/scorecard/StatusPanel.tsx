import { ErrorIcon, LockIcon } from '../icons';
import styles from './StatusPanel.module.css';

export function LoadError({ onRetry }: { onRetry: () => void }) {
  return (
    <section role="alert" className={styles.panel}>
      <span className={styles.danger}>
        <ErrorIcon size={30} />
      </span>
      <h1 className={styles.title}>Karne yüklenemedi</h1>
      <p className={styles.text}>Sunucuya ulaşılamadı. Bağlantınızı kontrol edip yeniden deneyin.</p>
      <button type="button" className={styles.button} onClick={onRetry}>
        Tekrar dene
      </button>
    </section>
  );
}

export function NoAccess() {
  return (
    <section role="alert" className={styles.panel}>
      <span className={styles.muted}>
        <LockIcon size={30} />
      </span>
      <h1 className={styles.title}>Bu sayfayı görüntüleyemiyorsunuz</h1>
      <p className={styles.text}>Hesabınıza bağlı bir kurum bulunamadı. Kurum sahibinden erişim isteyin.</p>
    </section>
  );
}
