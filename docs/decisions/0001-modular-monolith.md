# ADR 0001 — Modüler monolit

- Status: Accepted
- Date: 2026-12-12

## Context
Ürün, teklif → iş → gelir planı → tahsilat → hedef zincirini tek veri akışı olarak yürütür. Teklif
kazanıldığında teklif durumu, iş ve gelir planı satırları birlikte oluşmalıdır (BR-2). Ölçek küçüktür:
kurum başına ≤10 kullanıcı, ≤2.000 teklif/yıl. Ekip küçüktür. Öte yandan alanlar (satış, gelir, gider,
hedef) v2 entegrasyonlarıyla büyüyecektir.

## Decision
Sistemi tek ASP.NET Core uygulaması ve tek PostgreSQL veritabanı olarak kurarız. Kod, her biri kendi
şemasına sahip modüllere ayrılır; modüller yalnız açık arayüzleriyle (`Contracts`) konuşur ve sınırları
mimari testler korur.

## Consequences
- Kazanç: zincir tek veritabanı işleminde tutarlı kalır; dağıtım, izleme ve yerel geliştirme basittir.
- Kazanç: sınırlar testle korunduğu için bir modül ileride ayrılabilir.
- Bedel: modül başına arayüz ve proje yazmak, düz katmanlı yapıya göre başlangıçta daha çok iştir.
- Bedel: modüller birlikte dağıtılır ve ölçeklenir; birindeki ağır yük hepsini etkiler.
- Bedel: şemalar arası JOIN yapılamadığı için karne sorguları birden çok arayüz çağrısıyla toplanır.

## Alternatives considered
- **Katmanlı monolit** — daha az proje ister, ama alanlar arasında sınır koymaz; teklif, gelir ve hedef
  kodu zamanla birbirine karışır.
- **Daha az modül** (müşteri + satış + gelir tek modül) — daha az tören ister, ama çekirdek zincirin içinde
  sınır kalmaz ve "Revenue → Sales olmaz" kuralı zorlanamaz.

## Revisit triggers
- Karne, hedef ölçekte 2 saniyeyi aşarsa (şemalar arası okuma kuralı yeniden değerlendirilir).
- Bir modülün bağımsız dağıtılması ya da ölçeklenmesi gerekirse.
