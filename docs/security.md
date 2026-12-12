# Security

## Secrets
- Secrets never enter the repo, specs, prompts, or chat. `.env` is gitignored; provide `.env.example`.
- Agents never print secret values, even when debugging.

## Input & output

- Her girdi API sınırında doğrulanır; önyüz doğrulaması yalnız kolaylıktır.
- Excel içe aktarım: dosya boyutu ve satır sayısı sınırlıdır; formül ve makro çalıştırılmaz. Sınır
  değerleri içe aktarım spec'inde belirlenir.
- SQL her zaman parametrelidir. React'in kaçışlaması `dangerouslySetInnerHTML` ile aşılmaz.
- Hata yanıtında yığın izi, SQL veya iç ayrıntı yoktur (`docs/conventions.md`, Error handling).
- **KVKK:** kişisel veri (ad, e-posta, telefon) ve tutarlar loglara yazılmaz; loglarda yalnız kimlik (ID) bulunur.

## AuthN / AuthZ

**Kiracı izolasyonu iki katmanlıdır** ([ADR 0002](decisions/0002-tenant-isolation-rls.md)): EF Core sorgu
filtresi ve PostgreSQL Row-Level Security. Uygulama, RLS'yi aşamayan bir veritabanı kullanıcısıyla
bağlanır. Başka kurumun kaydı 403 değil **404** döner. Arka plan işleri de tek bir kurumun bağlamında çalışır.

**Oturum:** ASP.NET Core Identity; HttpOnly + Secure + SameSite çerez ve CSRF koruması. Tarayıcı deposunda
token tutulmaz. Google ve Microsoft girişi OIDC iledir.

**Yetki:** varsayılan ret. Her uç nokta rolü sunucuda denetler; arayüzde gizlemek yetki sayılmaz.

| İşlem | Sahip | Satış | Finans | Görüntüleyici |
|---|---|---|---|---|
| Bütün ekranları ve tutarları görme | ✓ | ✓ | ✓ | ✓ |
| Müşteri ekleme/düzenleme | ✓ | ✓ | ✓ | – |
| Teklif açma, revizyon, sonuçlandırma | ✓ | ✓ | – | – |
| Kazanma sihirbazı (iş + ilk gelir planı) | ✓ | ✓ | – | – |
| Doğrudan iş, plan düzenleme, iş durumu | ✓ | – | ✓ | – |
| Tahsilat ve gider | ✓ | – | ✓ | – |
| Hedef girme | ✓ | – | – | – |
| Excel içe aktarım | ✓ | – | ✓ | – |
| Kullanıcı, rol ve kurum ayarları | ✓ | – | – | – |

## Dependencies

- Yeni kütüphane planda gerekçesiyle yazılır ve plan onayıyla girer.
- Kontrol edilenler: lisans, bakım durumu (son sürüm tarihi, açık sorunlar), bilinen güvenlik açıkları.
- Ticari veya copyleft lisans her zaman insana sorulur; `Approvals: auto` bunu kapsamaz.
- Sürümler kilit dosyalarıyla sabitlenir.

## Review lens
Security is a mandatory dimension of every independent review (see `prompts/review.md`), not a
separate afterthought phase.
