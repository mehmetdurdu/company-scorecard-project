# ADR 0002 — Kiracı izolasyonu: sorgu filtresi + Row-Level Security

- Status: Accepted
- Date: 2026-12-12

## Context
Bütün kurumlar aynı veritabanını paylaşır ve veriler ticari olarak hassastır (teklif tutarları, gelir,
gider). Bir kurumun başka kurumun rakamını görmesi ürün için telafi edilemez bir hatadır. EF Core sorgu
filtresi tek başına ham SQL'i ve `IgnoreQueryFilters` çağrılarını korumaz.

## Decision
Her kiracı tablosu `org_id` taşır ve iki katmanda korunur: EF Core sorgu filtresi ve PostgreSQL Row-Level
Security. Uygulama, RLS'yi aşamayan ve tablo sahibi olmayan bir veritabanı kullanıcısıyla bağlanır;
geçerli kurum her veritabanı işleminin başında ayarlanır.

## Consequences
- Kazanç: kodda unutulan bir filtre bile başka kurumun verisini döndürmez.
- Kazanç: izolasyon, gerçek PostgreSQL üzerinde testle kanıtlanabilir.
- Bedel: şema geçişleri için ayrı bir veritabanı kullanıcısı gerekir ve her yeni tabloya politika yazılır.
- Bedel: kurum bağlamı bağlantı havuzunda sızmamalıdır; ayar işlemle (transaction) sınırlı tutulmalıdır.
- Bedel: izolasyon testleri gerçek PostgreSQL ister; bellek içi veritabanıyla kanıtlanamaz.

## Alternatives considered
- **Yalnız sorgu filtresi** — kurulumu en basit seçenek, ama unutulan tek bir filtre sızıntı demektir.

## Revisit triggers
- Bir müşteri sözleşmeyle ayrı veritabanı isterse.
- RLS politikaları karne sorgularını ölçülebilir biçimde yavaşlatırsa.
