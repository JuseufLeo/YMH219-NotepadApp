# Not Defteri Uygulaması (Dosya İşlemleri + Serileştirme) — YMH219

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri. Kullanıcı başlık, içerik ve kategoriden oluşan notlar ekler, düzenler, siler ve arar. Notlar **System.Text.Json** ile serileştirilip bir JSON dosyasına yazılır; uygulama kapatılıp açıldığında otomatik olarak geri yüklenir. İstenen not, düz metin (**.txt**) dosyası olarak dışa aktarılabilir.

Bu proje **Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında hazırlanmıştır.

**Öğrenci:** Yusuf Aslan — **Numara:** 250541068

## Ekran Görüntüleri

| Not listesi ve düzenleme | Başlık/içerikte arama |
|---|---|
| ![Not listesi](screenshots/01-not-listesi.png) | ![Arama](screenshots/02-arama.png) |

**Hata yönetimi:** not dosyası bozuksa uygulama çökmez; dosyanın yedeği alınır, kullanıcı bilgilendirilir ve boş listeyle devam edilir.

![Bozuk dosya uyarısı](screenshots/03-bozuk-dosya.png)

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`), Windows Forms
- Dosya işlemleri: `System.IO` — `File`, `Directory`, `Path`, `StreamReader`, `StreamWriter`
- Serileştirme: `System.Text.Json` (`JsonSerializer`)
- Koleksiyonlar ve LINQ: `List<Not>`, `Where`, `OrderByDescending`, `Distinct`
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```bash
   git clone https://github.com/JuseufLeo/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.slnx` dosyasını **Visual Studio 2026** ile açın (.NET 10 SDK ve ".NET masaüstü geliştirme" iş yükü gerekir).
3. Yeşil **▶ NotepadApp** düğmesine basın (veya `F5`).

Komut satırından:
```bash
dotnet run --project NotepadApp
```

Notlar şu dosyada saklanır: `%AppData%\YMH219-NotepadApp\notlar.json`. Böylece program yeniden derlense veya farklı klasöre taşınsa da notlar kaybolmaz.

## Kullanım

1. Sağdaki **Başlık**, **Kategori** ve içerik alanlarını doldurup **💾 Kaydet**'e (Ctrl+S) basın; not listeye eklenir ve dosyaya kaydedilir.
2. Listeden bir not seçip değiştirin ve tekrar **Kaydet**'e basın; düzenleme tarihi güncellenir.
3. **🗑 Sil** ile seçili notu (onay sorusundan sonra) silin.
4. **📄 .txt Dışa Aktar** (Ctrl+E) ile seçili notu başlık, kategori ve tarihleriyle birlikte düz metin dosyasına kaydedin.
5. Soldaki **Ara** kutusuyla başlıkta veya içerikte arama yapın; altındaki listeden kategoriye göre filtreleyin.
6. **➕ Yeni Not** (Ctrl+N) boş bir not açar.

## Özellikler

- Not ekleme, listeleme, düzenleme ve silme
- Her notun **oluşturma** ve **son düzenleme** tarihi tutulur ve gösterilir
- **Otomatik kaydetme:** her ekleme/güncelleme/silmeden sonra notlar JSON dosyasına yazılır; açılışta otomatik yüklenir
- **.txt dışa aktarma** (dosya adı not başlığından önerilir)
- **Arama** (başlık + içerik, büyük/küçük harf duyarsız) ve **kategori** filtresi
- Kaydedilmemiş değişiklik varsa pencere başlığında `*` görünür; başka nota geçerken, yeni not açarken veya pencereyi kapatırken "Kaydedilsin mi?" diye sorulur
- Durum çubuğunda her işlemin sonucu; menü kısayolları (Ctrl+N, Ctrl+S, Ctrl+E)
- Listede her not iki satırda gösterilir: kalın başlık, altında kategori ve tarih

## Hata Yönetimi

- **Not dosyası yoksa** (ilk çalıştırma): hata verilmez, boş listeyle başlanır; ilk kayıtta dosya oluşturulur
- **Not dosyası bozuksa:** `JsonException` yakalanır, dosyanın `notlar_bozuk_<tarih>.json` adıyla yedeği alınır, kullanıcıya bilgi verilir
- **Dosya okunamaz/yazılamazsa** (`IOException`, `UnauthorizedAccessException`): hata mesajı gösterilir, uygulama çalışmaya devam eder
- **Güvenli kaydetme:** notlar önce geçici dosyaya yazılır, sonra asıl dosyanın yerine konur; yazma yarıda kesilse bile eski not dosyası bozulmaz
- Başlığı boş not kaydedilmez; kullanıcı uyarılır

## Proje Yapısı (Sınıflar)

| Dosya | Görevi |
|---|---|
| `Not.cs` | Tek bir not: başlık, içerik, kategori, oluşturma/düzenleme tarihi, arama yardımcısı |
| `NotDeposu.cs` | `List<Not>` ile notları yönetir (ekle, güncelle, sil, filtrele) ve JSON dosyasına kaydeder/yükler |
| `NotYuklemeException.cs` | Bozuk not dosyası için özel istisna sınıfı |
| `TxtDisaAktarici.cs` | Bir notu `StreamWriter` ile .txt dosyasına yazar, dosya adı önerir |
| `MainForm.cs` | Arayüz: liste, düzenleme alanı, butonlar, menü, arama, durum çubuğu |

Dosya ve koleksiyon işlemleri `NotDeposu` sınıfındadır; form yalnızca kullanıcı etkileşimini yönetir.

## Bilinen Sınırlamalar / Geliştirme Notları

- Notlar düz metin olarak saklanır; RichTextBox'taki kalın/italik gibi biçimlendirmeler kaydedilmez.
- Tek kullanıcı ve tek dosya içindir; aynı anda iki pencerede düzenleme desteklenmez.
- Notlar şifrelenmeden saklanır; hassas bilgi yazılmamalıdır.
- İleride eklenebilecekler: etiket (birden fazla kategori), notları JSON olarak içe/dışa aktarma, zengin metin biçimlendirme.
