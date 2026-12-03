<a name="top"></a>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/hero-dark.svg">
  <img alt="UmutVar — Yardım doğru kişiye, bir kez. C# · .NET Framework 4.7.2 · Windows Forms · Access" src=".github/readme/assets/hero-light.svg" width="100%">
</picture>

<p align="center">
<a href="#genel"><picture><source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/nav-genel-dark.svg"><img alt="01 Genel Bakış" src=".github/readme/assets/nav-genel-light.svg"></picture></a>
<a href="#nasil"><picture><source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/nav-nasil-dark.svg"><img alt="02 Nasıl Çalışır" src=".github/readme/assets/nav-nasil-light.svg"></picture></a>
<a href="#kurulum"><picture><source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/nav-kurulum-dark.svg"><img alt="03 Kurulum" src=".github/readme/assets/nav-kurulum-light.svg"></picture></a>
<a href="#gizlilik"><picture><source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/nav-gizlilik-dark.svg"><img alt="04 Veri Gizliliği" src=".github/readme/assets/nav-gizlilik-light.svg"></picture></a>
<a href="#gelistirme"><picture><source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/nav-gelistirme-dark.svg"><img alt="05 Geliştirme" src=".github/readme/assets/nav-gelistirme-light.svg"></picture></a>
</p>

<a href="pics/fig01-kaydet-ara-sil.png"><img alt="UmutVar ana ekranı: üstte arama ve yardım listesi, altta yeni kayıt ve silme panelleri" src="pics/fig01-kaydet-ara-sil.png" width="100%"></a>
<p align="right"><sub><code>FIG. 01</code> &nbsp;KAYDET · ARA · SİL &nbsp;·&nbsp; örnek verilerle</sub></p>

<br>

<a name="genel"></a>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/sec-genel-dark.svg">
  <img alt="01 — Genel Bakış" src=".github/readme/assets/sec-genel-light.svg" width="100%">
</picture>

**UmutVar**, 2023 Kahramanmaraş depremlerinin ardından yardım dağıtımını kayıt altına almak için yazılmış bir masaüstü uygulaması. Amaç iki sorunu çözmekti: yardım tırlarının yağmalanmasını önlemek ve aynı kişinin gereksiz yere birden fazla kez yardım almasının önüne geçmek. Her teslimat, yardımı alan kişinin kimlik ve iletişim bilgileriyle birlikte kaydedilir. Aynı T.C. kimlik numarası tekrar geldiğinde görevli, daha önce ne zaman ve kaç kez yardım verildiğini görür.

Uygulama deprem bölgesinde fiilen kullanıldı. Acil bir ihtiyaca cevap verdiği için öncelik hız ve sadelikti. Sunucu, internet ya da kurulum gerektirmez: tek bir `.exe` ve tek bir Access dosyasıyla çalışır.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/stats-dark.svg">
  <img alt="2023 sahada · kayıt başına 8 alan · 11 haneli T.C. doğrulama · tek dosya veritabanı" src=".github/readme/assets/stats-light.svg" width="100%">
</picture>

<div align="right"><sub><a href="#top">↑ BAŞA DÖN</a></sub></div>

<a name="nasil"></a>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/sec-nasil-dark.svg">
  <img alt="02 — Nasıl Çalışır" src=".github/readme/assets/sec-nasil-light.svg" width="100%">
</picture>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/flow-dark.svg">
  <img alt="Kayıt akışı: Görevli → EKLE formu → T.C. sorgu → deprem.mdb → Liste; T.C. sorgu ↔ Önceki yardım uyarısı" src=".github/readme/assets/flow-light.svg" width="100%">
</picture>

<table>
<tr>
<td width="50%" valign="top">

**Ekran**

| Bölüm | İşlev |
|:--|:--|
| <kbd>LİSTEYİ YENİLE</kbd> | Tüm kayıtları en yeniden eskiye listeler |
| <kbd>AD SOYAD</kbd> <kbd>T.C. KİMLİK</kbd> | Yazdıkça listeyi süzer, ikisi birlikte çalışır |
| <kbd>EKLE</kbd> | Yeni yardım kaydı, tarih kayıt anında alınır |
| <kbd>SİL</kbd> | T.C.'ye ait kayıtları onay alarak siler |

</td>
<td width="50%" valign="top">

**Kayıt sırasında**

| Durum | Sonuç |
|:--|:--|
| <kbd>ad boş</kbd> | Kayıt yapılmaz |
| <kbd>T.C. 11 hane değil</kbd> | Kayıt yapılmaz |
| <kbd>T.C. algoritmaya uymuyor</kbd> | Uyarı, görevli onaylarsa kaydedilir |
| <kbd>daha önce yardım almış</kbd> | Kaç kez ve son tarih gösterilir, onay istenir |

</td>
</tr>
</table>

<details>
<summary><code>02.1</code> <b>Kayıt alanları</b> <sub>· deprem tablosu · 9 sütun</sub></summary>
<br>

| Sütun | Ekranda | İçerik |
|:--|:--|:--|
| `Kimlik` | — | Otomatik artan anahtar |
| `adsoyad` | AD SOYAD | Yardımı alan kişi |
| `tc` | T.C. KİMLİK | 11 haneli kimlik numarası |
| `kisi` | KİŞİ SAYISI | Hanedeki kişi sayısı |
| `tel` | TELEFON | İletişim numarası |
| `adres` | ADRES | Kalınan yer: mahalle, çadır ya da konteyner kent |
| `yardim` | VERİLEN MALZEMELER | Teslim edilenler, serbest metin |
| `sayfa` | SAYFA | Eski kayıtlarla uyum için tutulur, formdan girilmez |
| `tarih` | TARİH | Kayıt anı, `gg.aa.yyyy ss:dd:sn` |

</details>

<details>
<summary><code>02.2</code> <b>T.C. kimlik doğrulama</b> <sub>· 10. ve 11. hane kontrolü</sub></summary>
<br>

Numara 11 haneli olmalı ve `0` ile başlamamalı. Ardından resmi algoritma uygulanır:

```
10. hane = ((1+3+5+7+9. haneler) × 7 − (2+4+6+8. haneler)) mod 10
11. hane = (ilk 10 hanenin toplamı) mod 10
```

Algoritmaya uymayan bir numara kaydı engellemez, yalnızca uyarı verir. Numara yanlış hatırlanmış ya da yanlış yazılmış olabilir, son karar görevlide kalır.

</details>

<div align="right"><sub><a href="#top">↑ BAŞA DÖN</a></sub></div>

<a name="kurulum"></a>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/sec-kurulum-dark.svg">
  <img alt="03 — Kurulum" src=".github/readme/assets/sec-kurulum-light.svg" width="100%">
</picture>

<table>
<tr>
<td width="33%" valign="top">

**`1` Gereksinimler**

Windows 7 SP1 ve üzeri, .NET Framework 4.7.2.<br>
Derlemek için Visual Studio 2022 ve **.NET masaüstü geliştirme** iş yükü.

</td>
<td width="33%" valign="top">

**`2` Derle**

`umutvar.sln` dosyasını aç, **Release** seç ve derle. Proje **x86** hedefler, çünkü Jet OLEDB 4.0 yalnızca 32-bit çalışır.

</td>
<td width="33%" valign="top">

**`3` Çalıştır**

`umutvar.exe`'yi aç. Veritabanı yoksa ilk açılışta boş bir `deprem.mdb` oluşturulur.

Kayıt girmeye başla.

</td>
</tr>
</table>

<details>
<summary><code>03.1</code> <b>Veritabanı yolu</b> <sub>· App.config · 3 öncelik</sub></summary>
<br>

Uygulama veritabanını şu sırayla arar:

1. `umutvar.exe.config` içindeki `DatabasePath` ayarı. Göreli yol exe klasörüne göre çözülür, `%LOCALAPPDATA%` gibi değişkenler kullanılabilir.
2. Ayar boşsa ve `C:\deprem.mdb` varsa o dosya. İlk sürüm bu yolu kullanıyordu, sahadaki kurulumlar bozulmasın diye korunuyor.
3. İkisi de yoksa exe'nin yanındaki `deprem.mdb`.

```xml
<appSettings>
    <add key="DatabasePath" value="%LOCALAPPDATA%\UmutVar\deprem.mdb" />
</appSettings>
```

Uygulama `Program Files` altına kurulacaksa 1. seçeneği kullan. O klasöre normal kullanıcı yazamaz.

</details>

<details>
<summary><code>03.2</code> <b>Sorun giderme</b> <sub>· 4 yaygın durum</sub></summary>
<br>

| Belirti | Kontrol et |
|:--|:--|
| `Microsoft.Jet.OLEDB.4.0 sağlayıcısı kayıtlı değil` | Uygulama 64-bit derlenmiş. Proje ayarlarında platform hedefinin **x86** olduğunu kontrol et. |
| `Veritabanına ulaşılamadı` | Dosya yolu doğru mu, klasöre yazma izni var mı? Dosya Access'te açık kalmış olabilir, `.ldb` kilit dosyası varsa Access'i kapat. |
| `ADOX bileşeni bulunamadı` | Veritabanı otomatik oluşturulamadı. Boş bir `deprem.mdb` dosyasını elle kopyala ya da `DatabasePath` ile mevcut bir dosyayı göster. |
| Arama sonuç vermiyor | Ad ve T.C. kutuları birlikte süzer. İkisinden birini temizle ya da <kbd>LİSTEYİ YENİLE</kbd>'ye bas. |

</details>

<div align="right"><sub><a href="#top">↑ BAŞA DÖN</a></sub></div>

<a name="gizlilik"></a>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/sec-gizlilik-dark.svg">
  <img alt="04 — Veri Gizliliği" src=".github/readme/assets/sec-gizlilik-light.svg" width="100%">
</picture>

Veritabanı, afetzedelerin adını, kimlik numarasını, telefonunu ve adresini tutar. Bu bilgiler KVKK kapsamında kişisel veridir ve korunmaları gerekir.

| Kural | Neden |
|:--|:--|
| `.mdb` dosyalarını repoya ekleme | `.gitignore` bunu engeller. Dosya bir kez commit'lenirse silmek yetmez, git geçmişinde kalır. |
| Paylaşmadan önce **Sıkıştır ve Onar** | Access silinen kayıtları dosyadan hemen temizlemez. Boş görünen bir dosyada eski veriler hâlâ okunabilir. |
| Ekran görüntülerinde gerçek veri kullanma | Bu sayfadaki görüntü tamamen örnek verilerle alınmıştır. |
| İş bitince veriyi sil | Dağıtım tamamlandığında gerekmeyen kayıtları saklama, yedekleriyle birlikte imha et. |

<div align="right"><sub><a href="#top">↑ BAŞA DÖN</a></sub></div>

<a name="gelistirme"></a>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/sec-gelistirme-dark.svg">
  <img alt="05 — Geliştirme" src=".github/readme/assets/sec-gelistirme-light.svg" width="100%">
</picture>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/specs-dark.svg">
  <img alt="Teknik özellikler: C#, .NET Framework 4.7.2, Windows Forms, Access .mdb, Jet OLEDB 4.0, x86, Windows 7 SP1+, sunucu gerekmez, 8 alan, Şubat 2023" src=".github/readme/assets/specs-light.svg" width="100%">
</picture>

<details>
<summary><code>05.1</code> <b>Proje yapısı</b></summary>
<br>

```
UmutVar
├── umutvar/
│   ├── Form1.cs            veritabanı işlemleri ve form olayları
│   ├── Form1.Designer.cs   ekran yerleşimi
│   ├── Program.cs          giriş noktası
│   ├── App.config          DatabasePath ayarı
│   └── Resources/          uygulama görselleri
├── pics/               ekran görüntüsü (FIG. 01)
├── umutvar.sln
└── .github/readme/     README içeriği (project.json) · görseller kaantium/kaantium_template kit ile üretilir
```

</details>

<details>
<summary><code>05.2</code> <b>Sürüm notları</b> <sub>· v1 sahada · v2 bakım</sub></summary>
<br>

**v2 · 2026**

- [x] Tüm sorgular parametreli, SQL injection kapatıldı
- [x] Mükerrer yardım uyarısı ve T.C. doğrulama
- [x] Ad ile arama düzeltildi, silme öncesi onay
- [x] Veritabanı yolu ayarlanabilir, yoksa otomatik oluşturulur
- [x] x86 hedefi, Segoe UI ve yeniden düzenlenen ekran
- [x] Kişisel veri içeren dosyalar repodan ve geçmişten çıkarıldı

**v1 · Şubat 2023**

- [x] Kayıt ekleme, silme, T.C. ile arama
- [x] Access veritabanı, deprem bölgesinde kullanım

</details>

<br>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset=".github/readme/assets/footer-dark.svg">
  <img alt="KAANTIUM — Her proje bir element." src=".github/readme/assets/footer-light.svg" width="100%">
</picture>
