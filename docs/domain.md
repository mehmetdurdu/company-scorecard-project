# Domain

Şirket Karnesi (Company Scorecard): 5–100 kişilik KOBİ'ler için yönetim karnesi. Teklif, iş, gelir
planı, tahsilat, gider ve hedefi tek zincirde birleştirir. CRM ve muhasebe programı **değildir**.

## Ubiquitous language

| Term | Meaning | Notes / not to be confused with |
|---|---|---|
| Kurum — `Organization` | Kiracı; bütün veriler bir kuruma aittir. Para birimi (tek), mali yıl başlangıcı, saat dilimi ve gider kategorileri kurum ayarıdır. | Müşteri değildir. |
| Müşteri — `Customer` | Hafif kart: unvan, iletişim, etiketler. Teklif ve işlerin bağlandığı çapa. | İletişim geçmişi ve aktivite tutulmaz (CRM değil). |
| Teklif — `Quote` | `TKF-YYYY-NNN` numaralı, sürümlü kayıt. TASLAK → GÖNDERİLDİ → (REVİZYONDA ⇄ GÖNDERİLDİ) → KAZANILDI \| KAYBEDİLDİ \| VAZGEÇİLDİ. | Revizyon ayrı teklif değildir. |
| Revizyon — `QuoteRevision` | Teklifin sürümü (R0, R1, …): tutar, kapsam notu, tarih. Son sürüm geçerlidir. | |
| Teklif Hattı — `Pipeline` | Açık tekliflerin (TASLAK, GÖNDERİLDİ, REVİZYONDA) listesi ve toplamı. | |
| İş — `Job` | `İŞ-NNN` numaralı sözleşme. Kazanılan tekliften doğar ya da teklifsiz açılır. AKTİF → TAMAMLANDI \| İPTAL. | Teklif değildir; "job" arka plan görevi anlamında kullanılmaz. |
| Dağıtım şablonu — `AllocationTemplate` | İş tutarını aylara dağıtma yöntemi: tek seferlik / N eşit taksit / aylık tekrarlı (bitişli veya süresiz) / elle. | |
| Gelir Planı Satırı — `RevenueLine` | İşin bir döneme düşen payı: dönem, vade tarihi, planlanan tutar. BEKLİYOR → TAHSİL EDİLDİ. | Fatura değildir. |
| Dönem — `Period` | Takvim ayı (YYYY-AA). | Vade tarihi değildir. |
| Vade tarihi — `DueDate` | Satırın ödenmesi beklenen gün. | Dönemden ayrı bir alandır. |
| Tahsilat — `Collection` | Bir satırın tahsil edildi işaretlenmesi: tarih ve isteğe bağlı not. | Ayrı varlık değildir. |
| Geciken tahsilat — `Overdue` | Vadesi geçmiş BEKLİYOR satırı. | Saklanan durum değil, hesaplanan görünümdür. |
| Gider — `Expense` | Tarih, kategori, tutar; isteğe bağlı aylık tekrar kuralı. | |
| Hedef — `Target` | Dönem × metrik. v1'in tek metriği tahsil edilen gelirdir. | |
| Gerçekleşme — `Actual` | Tahsil edilen gelirin aya düşen toplamı. | Planlanan tutar değildir. |
| Kazanma oranı — `WinRate` | Bkz. BR-7. | |
| Karne — `Scorecard` | Hesaplanan görünüm: hedef/gerçekleşme, açık hat, gelir−gider, geciken tahsilat, projeksiyon. | Varlık değildir, tablosu yoktur. |

## Business rules

Teklif
- **BR-1:** Revizyon aynı teklifin yeni sürümüdür; eski sürüm değiştirilmez ve silinmez.
- **BR-2:** Teklif KAZANILDI olduğunda son sürümün tutarı sözleşme tutarı olur. Teklif durumu, iş ve
  gelir planı satırları birlikte oluşur ya da hiçbiri oluşmaz.
- **BR-3:** KAYBEDİLDİ için neden kodu zorunludur: fiyat / rakip / zamanlama / diğer.
- **BR-4:** Teklif yaşı, ilk gönderim tarihinden bugüne geçen gündür; taslakta oluşturma tarihinden sayılır.
- **BR-5:** İş teklifsiz de açılabilir.
- **BR-6:** `TKF-YYYY-NNN` ve `İŞ-NNN` numaraları kurum içinde tekildir.
- **BR-7:** Kazanma oranı = kazanılan / (kazanılan + kaybedilen). VAZGEÇİLDİ sayılmaz.

Gelir planı ve tahsilat
- **BR-8:** Satırların toplamı sözleşme tutarına eşittir. Süresiz işte tutar aylıktır, bu kural uygulanmaz.
- **BR-9:** N eşit taksitte bölünmeyen fark son taksite eklenir.
- **BR-10:** Vade tarihinin varsayılanı dönemin son günüdür; satır bazında değiştirilebilir.
- **BR-11:** BEKLİYOR + vade tarihi bugünden önce = GECİKTİ. Gecikme günü vade tarihinden sayılır.
- **BR-12:** Kısmi tahsilat satırı böler: ödenen kısım TAHSİL EDİLDİ olur, kalan kısım aynı dönem ve
  vadeyle yeni bir BEKLİYOR satırı olur. İki satır birbirine bağlı kalır.
- **BR-13:** Tahsilat geri alınabilir; satır BEKLİYOR'a döner.
- **BR-14:** İptal edilen işin bekleyen satırları plan, gecikme ve projeksiyondan düşer; tahsil
  edilenler gerçekleşmede kalır.

Gerçekleşme, hedef ve projeksiyon
- **BR-15:** Nakit esası: gerçekleşme **tahsilat tarihinin ayına** yazılır, satırın dönemine değil.
  (Brief'in Ekran 3 mockup'ı 02.11'deki tahsilatı Ekim'e yazar; geçerli olan bu kuraldır.)
- **BR-16:** Çeyrek ve yıl hedefi, ay hedeflerinin toplamıdır. Elle girilen çeyrek hedefi yalnız
  kontrol içindir; farkı uyarı olarak gösterilir.
- **BR-17:** Hedef değişikliği tarihçelidir: kim, ne zaman, eski değer.
- **BR-18:** Projeksiyon = bekleyen satırlar + tekrarlı giderler. Bitişi olan iş sözleşme sonuna kadar,
  süresiz iş ileriye doğru kayan 12 ay için satır üretir.
- **BR-19:** Tekrarlı gider her ay önerilir; onaylanınca gider kaydı olur, onaylanmadan gider sayılmaz.
- **BR-20:** Ay kilidi yoktur. Geçmiş ay düzeltilebilir; her düzeltme EventLog'a yazılır.
- **BR-21:** Bütün tutarlar KDV hariçtir ve ekranda böyle etiketlenir.

## Key domain invariants

- **Gerçekleşme hiçbir yerden elle girilmez;** zincirden (tahsilattan) akar. Kullanıcıya aynı veriyi iki
  kez girdiren tasarım reddedilir.
- Bir kurumun verisi başka bir kuruma hiçbir yoldan görünmez.
- `QuoteRevision` ve `EventLog` kayıtları değiştirilmez ve silinmez.
- Karne toplamları saklanmaz; her zaman kaynak kayıtlardan hesaplanır.

## Sensitive areas

- **Kiracı izolasyonu ve yetkilendirme** — kurum sınırı, rol kontrolü.
- **Kimlik ve oturum** — parola, Google/Microsoft girişi, davet, oturum çerezi.
- **Para hesabı** — dağıtım, bölme, tahsilat, gerçekleşme ve karne toplamları.

Müşteri iletişim bilgisi (KVKK) ayrı bir hassas alan değildir; `docs/security.md` kurallarıyla korunur.
