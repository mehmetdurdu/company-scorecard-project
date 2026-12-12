# Spec 0001 — Yürüyen iskelet: karne kabuğu ve kiracı izolasyonu

- Status: Shipped
- Mode: lite
- Plan: `specs/plans/0001-plan.md`
- Self-critique: done

## Intent
Geliştirme ekibi, özelliklere başlamadan önce ekrandan veritabanına kadar gerçekten çalışan en ince
ürünü istiyor. Kullanıcı uygulamayı açtığında Karne'nin düzenini ve kendi kurumunun adını görür; rakam
alanları boştur, çünkü onları dolduracak özellikler henüz yoktur. Başarı üç şeydir: ad gerçekten kayıttan
gelir; bir kurumun verisinin başka kuruma görünmediği ilk günden testle kanıtlanır; `./scripts/check`
gerçek adımlarla çalışır. Giriş, müşteri, teklif, iş, gider, hedef ve karne hesabı bu işte yapılmaz.

## Requirements
1. **Karne kabuğu.** Uygulama Karne ile açılır. Menü, başlık, dört kart, aylık grafik alanı, geciken
   tahsilatlar ve gider dağılımı brief Ekran 1'in sırasıyla yer alır. Bilinmeyen adres Karne'ye götürür.
2. **Gerçek kurum.** Menünün altındaki kurum adı kayıttan gelir. Dönem, kurumun saat dilimindeki bugüne
   göre belirlenir. Çeyrek takvim çeyreğidir.
3. **Boş değer.** Hesaplanmamış hiçbir değer rakam olarak gösterilmez; "—" ve kısa bir açıklama görünür.
4. **Kurum bağlamı.** Giriş özelliği gelene kadar geçerli kurum yalnız geliştirme ve test ortamında, sunucu
   ayarından belirlenir. İstekteki hiçbir bilgi kurumu belirlemez. Ayar yoksa, ayardaki kurum kayıtlı
   değilse ya da ortam başkaysa kimse bir kurumun verisini göremez.
5. **İki katmanlı izolasyon.** Kurum sınırı hem uygulamada hem veritabanında korunur (ADR 0002). Biri devre
   dışı kalsa bile diğeri başka kurumun kaydını okutmaz ve değiştirtmez.
6. **Modül sınırları.** `docs/architecture.md`'deki beş yasak bağımlılık kendiliğinden denetlenir.
7. **Tek doğrulama komutu.** `scripts/check.conf`'ta planlanan adımların hepsi etkindir.
8. **Mockup kuralı.** ADR 0003'ün kuralı, spec yazarının okuduğu `docs/conventions.md`'de yer alır.

## User experience
- Flow: kullanıcı uygulamayı açar → yükleniyor → kurumunun boş karnesini görür. Hata olursa "Tekrar dene"
  ile yeniden yükler.
- States:
  - **Boş kurum (başarılı):** başlık "Karne — <yıl> Q<n>"; "Çeyreğin durumu"; "Tüm tutarlar KDV hariç".
    Kartlar: hedef → gerçekleşen ("Henüz hedef girilmedi"), açık teklif hattı ("Henüz teklif yok"), bu ay
    gelir − gider ("Henüz kayıt yok"), geciken tahsilat ("Geciken tahsilat yok"). Grafikte içinde bulunulan
    ay dahil son 6 ayın adı ve "Hedef ve tahsilat girildikçe grafik oluşur." yazısı görünür.
  - **Yükleniyor:** aynı düzenin gri yer tutucuları ve "Karne yükleniyor…".
  - **Hata:** "Karne yüklenemedi", "Bir sorun oluştu. Bağlantınızı kontrol edip yeniden deneyin." ve
    "Tekrar dene" düğmesi. 10 saniyede yanıt gelmezse de bu durum görünür.
  - **Yetkisiz (kurum yok):** "Bu sayfayı görüntüleyemiyorsunuz", "Erişim için yöneticinize başvurun."
    Nedeni (ayar yok / kurum yok) söylenmez.
  - **Telefon:** tek sütun; menü, üstteki düğmeyle açılır ve kapanır.
- Menü: Karne · Teklif Hattı · İşler ve Gelir · Giderler · Hedefler · Ayarlar. Yalnız Karne etkindir;
  diğerleri pasiftir ve "Yakında" yazar.
- Design reference: https://claude.ai/artifact/8auHQEWo2SNQaLJ4fGHBtW — sürüm `1797071087-23d4`, 2026-12-12
  (yalnız sahibine açık). Görsel dayanak: brief Ekran 1 (yerelde, ADR 0003).
- Brief'ten sapmalar: sağ üstte kullanıcı adı yok (giriş yok); "son güncelleme" yok (veri yok); büyük
  harflerde Türkçe İ doğru yazılır; bazı gri yazılar kontrast için koyudur.
- Accessibility: ekran klavyeyle kullanılır ve odak görünür; telefon menüsü Esc ile kapanır ve odak düğmeye
  döner; yükleniyor ve hata durumları ekran okuyucuya duyurulur; yazı kontrastı en az 4,5:1; sayfa dili Türkçedir.

## Constraints & out of scope
- Sensitive area: Kiracı izolasyonu ve yetkilendirme. Plan onayı ve triage insandadır.
- Sürümler ve araçlar: `docs/conventions.md` ve `docs/testing.md`.
- Depo public: brief, brief'teki örnek şirket ve kişi adları, gizli bilgiler depoya girmez. Örnek kurum
  adları uydurmadır.
- Out of scope: giriş, kullanıcı ve rol; diğer ekranlar; karne hesabı ve örnek rakam; kurum oluşturma ve
  ayar ekranı; mali yıl başlangıcına göre çeyrek (hedef + karne spec'inde); canlı ortama kurulum.
- Split: proposed (a) iskelet + izolasyon + check, (b) karne kabuğu; kept as one — MehmetDurdu25, tek istek
  olarak verildi ve iskeletin amacı uçtan uca tek dilim.

## Acceptance criteria
- [x] AC-1 — Kayıtlı bir kurumun bağlamında Karne açılınca kurumun kayıttaki adı, menü, dört kart, grafik ve
  iki liste, User experience'taki sıra ve boş durum metinleriyle görünür; hiçbir alanda rakamla tutar yoktur.
- [x] AC-2 — Veri beklenirken yükleniyor durumu görünür ve ekran okuyucuya duyurulur.
- [x] AC-3 — Sunucu hata verince ya da 10 saniyede yanıt vermeyince hata durumu görünür, teknik ayrıntı
  görünmez; "Tekrar dene" yeniden yükler ve sunucu düzeldiyse karne açılır.
- [x] AC-4 — Kurum ayarı yoksa, ayardaki kurum kayıtlı değilse ya da ortam geliştirme/test değilse (ayar
  dolu olsa bile) yetkisiz durumu görünür ve hiçbir kurumun bilgisi dönmez.
- [x] AC-5 — A kurumunun bağlamında, istek adresinde, başlıklarında, çerezinde veya gövdesinde B kurumunun
  kimliği verilse de yalnız A'nın verisi döner.
- [x] AC-6 — A'nın bağlamında B'nin kaydı okunamaz ve değiştirilemez; uygulama katmanındaki filtre devre dışı
  bırakıldığında da, kurum bağlamı hiç ayarlanmadığında da sonuç boştur. Uygulamanın veritabanı kullanıcısı
  bu korumayı aşamaz ve A'dan sonra aynı bağlantıyı kullanan istek A'nın bağlamını devralmaz.
- [x] AC-7 — Dönem kurumun saat dilimine göredir: Europe/Istanbul'da 31.12.2026 23:59'da "2026 Q4",
  01.01.2027 00:00'da "2027 Q1" görünür; 6 aylık etiketler yıl sınırını doğru geçer.
- [x] AC-8 — Yalnız Karne menü öğesi etkindir; diğer beşi tıklamayla ve klavyeyle sayfa açmaz. Bilinmeyen
  adres Karne'yi açar.
- [x] AC-9 — 390 px genişlikte içerik tek sütundur ve yatay kaydırma yoktur; menü düğmeyle ve klavyeyle
  açılır, Esc ile kapanır, odak düğmeye döner.
- [x] AC-10 — Beş yasak bağımlılığın her biri için, ihlal edildiğinde kırmızıya dönen bir denetim vardır.
- [x] AC-11 — `scripts/check.conf`'ta planlanan dokuz adımın hepsi etkindir ve `./scripts/check` yeşildir;
  başarısız bir birim veya entegrasyon testi onu kırmızıya çevirir.
- [x] AC-12 — `docs/conventions.md`, arayüzü olan her spec'in brief'e uygun mockup bağlantısı ve sürümü
  taşıması kuralını içerir ve ADR 0003'e bağlanır; `docs/brief/` altındaki dosyalar git'e eklenemez.

## Definition of Done
- [x] Every acceptance criterion mapped to proof (test or reproducible observation)
- [x] `scripts/check` green
- [x] Independent review done; real findings fixed, noise rejected with written rationale, deferred ones in `specs/backlog.md`
- [x] Docs / ADRs updated if behavior or architecture changed
- [x] Spec moved to `specs/done/` (it becomes immutable there)

## Scorecard (fill at ship — honest numbers make the process improvable)
| Metric | Value |
|---|---|
| Spec revisions | 1 (R-08: hata ve yetkisiz metinleri) |
| Fix rounds | 3 |
| Review findings: real / noise / deferred | 12 / 0 / 2 (REVIEW 11 real; VERIFY 1 real, 2 deferred) |
| Regressions introduced | 1 (fix-2'nin getirdiği kararsız test; fix-3'te kapandı) |
| Bugs escaped to production | 0 (ship anında) |
