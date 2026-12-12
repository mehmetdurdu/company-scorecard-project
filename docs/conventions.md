# Conventions

## Language
- Chat language (interviews, sessions): Turkish (`tr`)
- Document language (docs/, specs, plans, ADRs, review and verify reports): Turkish (`tr`)
- Always English (protocol, not prose): ANEW core files, template headings and field labels,
  `Status:` values (Draft / Approved / In progress / Shipped), `Approved by / on:`, `Source:`.
- Code identifiers, branch names, commit messages: English. Alan terimlerinin kod karşılığı
  `docs/domain.md` sözlüğündeki addır (Quote, Job, RevenueLine).
- Product UI: Turkish.
- Agent messages (handoff summaries, refusals, `Next:` lines): chat language; command names, file
  paths and protocol fields verbatim.

## Language & framework versions

| Ne | Sürüm |
|---|---|
| .NET SDK / ASP.NET Core / EF Core | 10 (LTS, destek sonu 14.11.2028); Npgsql sağlayıcısı |
| PostgreSQL | 18 |
| Node.js (yalnız derleme ve test) | 26 LTS |
| React / TypeScript | 19 / `strict` açık; derleyici Vite, paket yöneticisi npm |

Sürümler yürüyen iskelette `global.json`, `.nvmrc` ve `package-lock.json` ile sabitlenir.

## Naming

- C#: tip ve üye PascalCase, yerel değişken camelCase; modül ad alanı `CompanyScorecard.<Module>`.
- React bileşeni `PascalCase.tsx`; testi yanında `PascalCase.test.tsx`.
- Veritabanı: snake_case; şema adı modül adıdır.
- Test adı davranışı anlatır ve kuralı anar: `BR9_remainder_goes_to_last_installment`.

## Mockup for UI specs

Arayüzü olan her spec, onaydan önce brief'in ilgili görsel örneğine uygun bir mockup'a bağlanır
([ADR 0003](decisions/0003-mockup-per-ui-spec.md)):
- `Design reference` satırı mockup'ın (Claude artifact) bağlantısını **ve onaylanan sürümünü** taşır;
  arayüzü olan spec'te "none" yazılmaz.
- Mockup, spec'in listelediği her ekran durumunu gösterir. Brief'ten her sapma spec'te gerekçesiyle yazılır.
- Brief'te örneği olmayan ekran (Giderler, Hedefler, telefon) aynı görsel dili kullanır.
- Onaydan sonra değişen mockup spec değişikliğidir (R-08).
- Brief yalnız yerelde, `docs/brief/` altında durur; depo public olduğu için git'e girmez.

## Error handling

- Beklenen iş kuralı hatası `Result` ile döner; istisna yalnız beklenmeyen durum içindir.
- API hataları ProblemDetails biçimindedir ve sabit bir hata kodu taşır; arayüz metni Türkçedir.
- Yığın izi, SQL, iç tip adı ve başka kurumun varlığı kullanıcıya hiçbir zaman sızmaz.

## Data rules

- **Para:** C#'ta `decimal`, veritabanında `numeric(18,2)`; `float`/`double` yasak. Kuruş saklanır,
  ekranda varsayılan olarak kuruşsuz ve bin ayracıyla gösterilir. API'de string taşınır.
- **Zaman:** olay anı UTC'dir (`timestamptz`). Vade, tahsilat ve gider tarihi yalnız gündür
  (`DateOnly` / `date`).
- **Bugün:** kurumun saat dilimine göre belirlenir (varsayılan Europe/Istanbul) ve `TimeProvider`'dan okunur.
- **Kimlik:** iç kimlik UUIDv7'dir. `TKF-YYYY-NNN` ve `İŞ-NNN` görünen numaradır, anahtar değildir.
- **Salt ekleme:** `event_log` ve `quote_revision` için UPDATE ve DELETE yoktur.

## Known traps
<!-- One line per trap: "<trap> — <what to do instead> — from <spec/finding>". Lines are added when
     triage marks a finding real and the reviewer says a build-time rule would have caught it; the
     human approves it at triage as Amendment A-n and the Developer writes it in the fix round.
     Builders read this section before the first plan step.
     A trap that tooling can catch moves to "Enforced by tooling" instead. -->
- Kültüre bağlı `ToUpper`/`ToLower` Türkçe I/İ yüzünden kodları ve e-posta eşleştirmeyi bozar —
  tanımlayıcılarda Ordinal/Invariant kullan — from bootstrap
- Npgsql `timestamptz` alanına yalnız UTC yazar — `DateTimeOffset`'i UTC'ye çevir, gün için `DateOnly`
  kullan — from bootstrap
- EF Core sorgu filtresi ham SQL'i ve `IgnoreQueryFilters`'ı korumaz — izolasyonu yalnız filtreye
  bırakma, RLS testini yaz — from bootstrap
- JavaScript `number` para hesabında kuruş kaybettirir — parayı string taşı, hesabı sunucuda yap —
  from bootstrap
- Görünen numarayı "en büyük + 1" ile üretmek eşzamanlı kayıtta çakışır — kurum başına kilitli sayaç ve
  tekil kısıt kullan — from bootstrap

- Kiracı işlemi dışındaki veritabanı sorgusu hata vermez, boş döner — okuma ve yazmayı
  `TenantDbContext.InTenantTransactionAsync` ile yap — from 0001
- Migration'da açılan kiracı tablosu kendiliğinden korunmaz — aynı migration'da `EnableTenantIsolation`
  çağır, varlığı `OwnedByTenant` ile tanıt — from 0001

## Enforced by tooling

`scripts/check` şunları zorlar:
- **C#:** nullable ve bütün uyarılar hata (`backend/Directory.Build.props`), biçim (`dotnet format`),
  yasak bağımlılıklar (`CompanyScorecard.ArchitectureTests`).
- **TypeScript:** `strict`, ESLint (`typescript-eslint` strict, React hooks).
- **Kiracı tabloları:** RLS'si veya politikası eksik bir tablo `TenantTableGuardTests`'i kırmızıya çevirir.
- **Sürümler:** `global.json`, `.nvmrc`, `packages.lock.json`, `package-lock.json`.
