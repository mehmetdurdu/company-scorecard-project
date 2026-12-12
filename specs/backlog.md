# Backlog — deferred findings

Findings triaged as **defer**: real, but fixed later by decision (`workflows/feature-development.md`,
step 7) — a human's, or `auto` by the Approvals rule (a Low/Info finding still reported after
fix-2 lands here with `Deferred by: auto`). Nothing lands here without that decision; noise is rejected in the triage record, not parked here.

- A criterion moved out at the ship gate (R-08, `→ moved to B-<n>`) lands here too, by the
  human's ship decision; the entry names the spec and criterion.
- One entry per finding, newest last. Delete the entry in the commit of the work that closes it.
- An entry that grows into new behavior becomes a spec (`specs/active/`), not a fix.

<!-- Format (labels stay English):
- **B-<n>** — <finding, one line> — Source: spec <NNNN>, review round <n> (<file:line>) — Severity: <…>
  — Recommendation: <the reviewer's action> — Deferred by: <name, or auto>, <YYYY-MM-DD>, <why>
  A decision deferred at bootstrap (its REPORT) uses Source: bootstrap <YYYY-MM-DD>.
-->

- **B-1** — Tahakkuk (hak ediş) esası gerçekleşme için kurum parametresi olsun mu — Source: bootstrap 2026-12-12 — Severity: Info
  — Recommendation: v1'de yalnız nakit; pilotta talep gelirse v2'de ele al — Deferred by: MehmetDurdu25, 2026-12-12, v1 sade kalsın
- **B-2** — Ay kapanışı kilidi — Source: bootstrap 2026-12-12 — Severity: Info
  — Recommendation: v1'de serbest + EventLog; pilotun geri bildirimiyle karar ver — Deferred by: MehmetDurdu25, 2026-12-12, pilot verisi gerekiyor
- **B-3** — Ek hedef metrikleri (yeni iş sayısı, marj, tahsilat oranı) — Source: bootstrap 2026-12-12 — Severity: Info
  — Recommendation: pilot sonrası, talep sırasına göre ekle — Deferred by: MehmetDurdu25, 2026-12-12, v1'in tek metriği tahsil edilen gelir
- **B-4** — Fiyatlama modeli (kurum başı / kullanıcı başı) — Source: bootstrap 2026-12-12 — Severity: Info
  — Recommendation: satış kararı; v1'de faturalama modülü yok — Deferred by: MehmetDurdu25, 2026-12-12, yazılımı etkilemiyor
- **B-5** — KDV dahil gösterim tercihi — Source: bootstrap 2026-12-12 — Severity: Info
  — Recommendation: parametre ekleme; her yerde 'KDV hariç' etiketi kullan, pilotta yeniden sor — Deferred by: MehmetDurdu25, 2026-12-12, v1 sade kalsın
- **B-6** — Yükleniyor ekranı mockup'tan farklı: kurum adı yer tutucusu ve ay adları yok, ay başına tek çubuk, dönemsiz başlıklar, farklı çizgi genişlikleri — Source: spec 0001, VERIFY round 1, I-1 (frontend/src/scorecard/ScorecardView.tsx) — Severity: Info
  — Recommendation: mockup'ı sonraki karne spec'inde uygulamayla eşitle — Deferred by: MehmetDurdu25, 2026-12-12, dönem adları yanıttan önce bilinemez, işlev kaybı yok
- **B-7** — Mockup'ta açık telefon menüsü durumu yok — Source: spec 0001, VERIFY round 1, I-2 (Karne-telefon mockup'ı) — Severity: Info
  — Recommendation: sonraki arayüz spec'inin mockup'ına ekle — Deferred by: MehmetDurdu25, 2026-12-12, uygulama spec'in metnine uyuyor
