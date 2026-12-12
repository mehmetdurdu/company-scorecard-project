# Architecture

## System overview

Şirket Karnesi çok kiracılı bir SaaS'tır: tek ASP.NET Core uygulaması, React önyüzü ve tek PostgreSQL
veritabanı. Stil **modüler monolittir**. Ölçek küçüktür (kurum başına ≤10 kullanıcı, ≤2.000 teklif/yıl)
ve "kazanıldı → iş + gelir planı" adımı tek veritabanı işleminde bitmelidir
([ADR 0001](decisions/0001-modular-monolith.md)). Kiracılar veritabanında Row-Level Security ile ayrılır
([ADR 0002](decisions/0002-tenant-isolation-rls.md)). Karne <2 sn içinde açılır.

## Modules / components and ownership

| Module | Single responsibility | Owns |
|---|---|---|
| Identity | Kurum, kullanıcı, rol ve oturum | Organization, User |
| Customers | Müşteri kartı | Customer |
| Sales | Teklif yaşam döngüsü ve sonuçlandırma | Quote, QuoteRevision |
| Revenue | İş, gelir planı, tahsilat | Job, RevenueLine |
| Expenses | Gider, kategori, tekrar kuralı | Expense, gider kategorileri |
| Targets | Hedef ve değişiklik tarihçesi | Target |
| Scorecard | Karneyi hesaplar, yalnız okur | hiçbir şey |
| Import | Excel'den müşteri, açık teklif ve gider aktarımı | hiçbir iş verisi |
| Digest | Haftalık karne e-postası | yalnız gönderim kaydı |
| SharedKernel | Ortak değer tipleri (para, dönem), Result, EventLog yazımı | EventLog |
| SharedKernel.Persistence | Kiracı veri erişiminin temeli: sorgu filtresi, yazma koruması, RLS kurulumu | hiçbir şey |

Her modülün PostgreSQL'de kendi şeması vardır. Önyüz ayrı bir uygulamadır ve yalnız HTTP API ile konuşur.

## Communication rules

- Modüller birbirini **doğrudan çağrıyla** ve yalnız hedef modülün açık arayüzünden (`Contracts`) çağırır.
- Birlikte tamamlanması gereken işler (teklif kazanma) aynı veritabanı işlemi içinde yapılır.
- Scorecard, verisini modüllerin açık sorgu arayüzlerinden alır.
- v1'de mesaj kuyruğu yoktur; ihtiyaç doğarsa ADR gerekir.
- Başka modülün kaydına yalnız kimliğiyle (ID) başvurulur; şemalar arası gezinti özelliği kurulmaz.

## Forbidden dependencies (make them testable)

1. Bir modül, başka modülün iç tiplerine veya tablolarına erişemez; yalnız `Contracts`'ını kullanır.
2. Modüller arasında döngü yoktur. Sales → Revenue olur, Revenue → Sales olmaz.
3. Scorecard hiçbir şey yazmaz. Digest dışında hiçbir modül Scorecard'a bağımlı olmaz.
4. Import veritabanına doğrudan yazmaz; modüllerin `Contracts`'ından geçer, iş kuralları atlanmaz.
5. Domain kodu ASP.NET Core'a, EF Core'a ve sistem saatine (`DateTime.Now`/`UtcNow`) bağımlı olmaz.

Domain kodu = `CompanyScorecard.SharedKernel` derlemesi (SharedKernel.Persistence hariç) +
`CompanyScorecard.<Module>.Domain` ad alanları. Denetimler: `backend/tests/CompanyScorecard.ArchitectureTests`;
her yasağın bilerek ihlal edilmiş örneği `backend/tests/ArchitectureFixtures` içindedir.

## Delivery order (v1)

Yürüyen iskelet → (1) kimlik + kiracı izolasyonu → (2) müşteri + teklif → (3) iş + gelir planı +
tahsilat → (4) hedef + karne → (5) gider → (6) Excel içe aktarım → (7) haftalık e-posta özeti.

## Deliberately out of scope

- **v1 dışı:** muhasebe entegrasyonu (Paraşüt/Logo), çoklu para birimi, teklif PDF'i, aktivite/görev
  takibi, dışa açık API, kurumsal SSO, bildirimler, senaryo analizi, tahakkuk esası, ay kilidi,
  faturalama/abonelik, on-prem kurulum.
- **Hiçbir zaman:** müşteri iletişim geçmişi ve pazarlama (CRM), resmi defter ve KDV hesabı (muhasebe).
- Mobil: yalnız karne ekranı telefonda düzgün okunur; giriş ekranları masaüstü içindir.
