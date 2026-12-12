# ADR 0003 — Arayüzü olan her spec brief'e uygun bir mockup'a bağlanır

- Status: Accepted
- Date: 2026-12-12

## Context
Ürünün brief'i üç ana ekranın (Karne, Teklif Hattı, İş ve Gelir Planı) görsel örneğini verir ve bilgi
mimarisinin korunmasını ister. Giderler ve Hedefler için örnek yoktur; boş, yükleniyor, hata, yetkisiz
ve telefon durumları hiçbir ekran için çizilmemiştir. Yalnız metinle yazılan bir spec bu boşlukları
BUILD'de ajanın tahminine bırakır; görsel uyum da ancak iş bittikten sonra, SHIP'te fark edilir.
ANEW-0008 tasarım bağlantısını ister, ama tasarım yoksa "none" yazmaya izin verir. Depo herkese
açıktır; brief ise açık değildir.

## Decision
Arayüzü olan her spec için ANALYZE'da, spec onayından önce, brief'in ilgili görsel örneğine uygun bir
mockup üretilir ve Claude artifact'i olarak kullanıcıya gösterilir; spec'in `Design reference` satırı
mockup'ın bağlantısını ve onaylanan sürümünü taşır. Bu projede ANEW-0008'in "none — the flow above is
the design" seçeneği arayüzü olan spec'lerde kullanılmaz.

Uygulama kuralları:
- Mockup, spec'in listelediği her ekran durumunu gösterir. Brief'ten her sapma spec'te gerekçesiyle yazılır.
- Brief'te örneği olmayan ekran (Giderler, Hedefler, telefon) aynı görsel dili kullanır.
- Brief ile `docs/domain.md` çelişirse `docs/domain.md` geçerlidir (ör. BR-15).
- Onaydan sonra değişen mockup spec değişikliğidir (R-08).
- Brief depoya girmez: yerelde `docs/brief/` altında durur ve `.gitignore`'dadır. Mockup dosyaları ve
  ekran görüntüleri de depoya konmaz (ANEW-0006).

## Consequences
- Kazanç: görünüm, kod yazılmadan önce onaylanır; VERIFY neyle karşılaştıracağını bilir.
- Kazanç: ekranlar özellikten özelliğe aynı görsel dilde kalır.
- Bedel: arayüzü olan her spec'in ANALYZE aşaması uzar; küçük bir arayüz değişikliği de mockup'ı günceller.
- Bedel: artifact varsayılan olarak yalnız sahibine açıktır. Depoyu okuyan herkes bağlantıyı görür ama
  açamaz; bu yüzden spec'in metni mockup olmadan da tek başına anlaşılır olmalıdır.
- Bedel: brief yalnız yerelde durduğu için yedeği depo değildir; yeni bir geliştirici onu ayrıca almalıdır.

## Alternatives considered
- **Yalnız brief'in görselleri** — ek iş istemez; ama üç ekranın yalnız dolu halini gösterir.
- **Mockup'ı depoda tutmak** — sürümü koda bağlar; ama ANEW-0006'ya aykırıdır ve public depoda brief'in
  içeriğini yayımlar.
- **Mockup'ı isteğe bağlı bırakmak (ANEW-0008'in hali)** — daha hızlıdır; ama durumlar yine çizilmeden kalır.

## Revisit triggers
- Claude artifact'lerine erişim kaybolursa ya da ekip başka bir tasarım aracına geçerse.
- Mockup güncellemesi küçük değişiklikleri belirgin biçimde yavaşlatırsa.
- Depo private olursa (brief'in yeri yeniden değerlendirilir).
