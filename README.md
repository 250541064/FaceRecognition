# YMH219 - OpenCV ile Yüz Algılama ve Tanıma (Derin Öğrenme)

OpenCvSharp kullanılarak kameradan veya dosyadan görüntü alan, yüzleri **YuNet** derin öğrenme modeliyle algılayıp işaretleyen ve yerel bir örnek kümesi üzerinde **SFace** derin öğrenme modeliyle yüz tanıma/etiketleme yapan Windows Forms uygulaması.

> **Kapsam:** Bu çalışma yalnızca ders kapsamında, yerel ve **gönüllü** örneklerle kullanılmak içindir. Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya uzaktan izleme amacıyla kullanılmamalıdır. Örnek görüntüler yalnızca yerel bilgisayarda saklanır, hiçbir yere gönderilmez.

## Kullanılan Teknolojiler

- C# / .NET 8 (`net8.0-windows`, x64)
- Windows Forms
- NuGet paketleri (4.13.0.20260627):
  - **`OpenCvSharp4`** — OpenCV'nin C# sarmalayıcısı (`FaceDetectorYN`, DNN modülü)
  - **`OpenCvSharp4.runtime.win`** — Windows için OpenCV yerel dosyaları
  - **`OpenCvSharp4.Extensions`** — `Mat` ↔ `Bitmap` dönüşümü
- Modeller ([OpenCV Model Zoo](https://github.com/opencv/opencv_zoo), `Models/` klasöründe):
  - **YuNet** (`face_detection_yunet_2023mar.onnx`) — CNN tabanlı yüz algılama + 5 yüz noktası
  - **SFace** (`face_recognition_sface_2021dec.onnx`) — yüzü 128 boyutlu vektöre çeviren tanıma ağı

## Nasıl Çalışır?

1. **Algılama (YuNet):** Her karede yüz kutuları ve 5 nokta (2 göz, burun, 2 ağız köşesi) bulunur.
2. **Hizalama:** 5 nokta, benzerlik dönüşümüyle (`EstimateAffinePartial2D`) standart konumlara taşınır → 112×112 yüz. Böylece baş eğik olsa da yüz hep aynı şekilde "okunur".
3. **Vektör çıkarma (SFace):** Hizalanmış yüz, ağdan geçirilip 128 sayılık bir yüz vektörüne dönüştürülür (L2 normalize).
4. **Tanıma:** Vektör, kayıtlı her kişinin örnekleriyle **kosinüs benzerliği** ile karşılaştırılır. Kişi skoru = en benzer 3 örneğin ortalaması. En yüksek skor eşiği (varsayılan 0.40; OpenCV önerisi 0.363) geçerse kişi tanınır.

Eski Haar Cascade + LBPH yöntemine göre ışık, açı ve gözlük değişimlerine çok daha dayanıklıdır; yeni örnek eklendiğinde yeniden eğitim gerekmez.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/<kullanici-adi>/YMH219-FaceRecognition.git`
2. `YMH219-FaceRecognition.sln` dosyasını Visual Studio 2022 ile açın. NuGet paketleri derleme sırasında otomatik indirilir.
3. `F5` ile çalıştırın.
4. **Kamera Başlat**'a basın (Windows gizlilik ayarlarında kamera erişimi açık olmalı).

### Yeni yüz kaydı (Fotoğraf → Analiz → Etiket)

Kayıt **yalnızca canlı kamerayla** yapılır; dosyadan fotoğraf yüklenmez. **+ Yeni Kişi Kaydet**'e basınca sihirbaz açılır (kamera kapalıysa kendisi açar):

**1. Aşama — 10 açıdan fotoğraf.** Sistem her adımda bir açı ister, fotoğrafı kameradan çeker (**Fotoğraf Çek** / `Space`) ve hemen kaydeder (`FaceData/.yeni_kayit/`).

| # | Açı | # | Açı |
|---|---|---|---|
| 1 | Düz bakış | 6 | Çene yukarı |
| 2 | Hafif sağa | 7 | Baş aşağı |
| 3 | Daha fazla sağa | 8 | Sağ omza yatık |
| 4 | Hafif sola | 9 | Sol omza yatık |
| 5 | Daha fazla sola | 10 | Gülümseme |

- Görüntü ayna gibi gösterilir; poz uygunsa çerçeve **yeşil** olur.
- Karede birden fazla yüz varsa veya yüz net değilse çekim yapılmaz.
- Beğenilmeyen fotoğraf listeden seçilip **silinir** (`Del`) veya seçilip **yeniden çekilir**.

**2. Aşama — Analiz.** 10 fotoğraf tamamlanınca **Analiz Et**: her fotoğrafın SFace yüz vektörü ortalama yüz vektörüyle karşılaştırılır.
- Tüm fotoğraflar aynı kişiye aitse (benzerlik ≥ %40) analiz başarılı olur ve rapor ekranda gösterilir.
- Farklı kişiye ait görünen veya yüzü okunamayan fotoğraflar **kırmızı** işaretlenir; bunlar yeniden çekilmeden etiket atanamaz.
- Yüz veritabanında zaten kayıtlı birine benziyorsa bu belirtilir.

**3. Aşama — Etiket atama.** Analizi geçen yüz verisine etiket (kişi adı) yazılır ve **Etiketi Ata ve Kaydet**'e basılır. Fotoğraflar `FaceData/<etiket>/` klasörüne taşınır, yüz vektörleri `faces_db.json` veritabanına yazılır.

Pencere kapanınca ana ekran **canlı algılamaya** döner; bu kişi kadraja girdiğinde yüzünün üstünde **etiketi** görünür. Etiketlenmeden kapatılan kayıtların fotoğrafları silinir.

### Kayıt yeri ve veritabanı

```
FaceRecognition/FaceData/
├── faces_db.json            Yüz veritabanı: kişiler, fotoğraf dosyaları, 128 boyutlu SFace vektörleri
└── <kişi adı>/
    ├── 01_duz.png
    └── ... 10_gulumseme.png
```

- Klasör proje dizinindedir; `git add` ile commit'lenip GitHub'da görünür (ayrıntı: [FaceData/README.md](FaceRecognition/FaceData/README.md)).
- Açılışta veritabanı dosyası **varsa** ondan okunur ve klasörle eşitlenir (klasörden elle silinen kişi/fotoğraf veritabanından da çıkarılır). Dosya **yoksa** fotoğraflardan otomatik oluşturulur.
- **Seçili Kişiyi Sil:** kişinin 10 fotoğrafı, klasörü ve veritabanı kaydı birlikte silinir.
- **Tüm Kayıtları Sil:** tüm kişiler klasörden ve veritabanından silinir.
- **Veriyi Yenile:** veritabanını sıfırlayıp tüm vektörleri fotoğraflardan yeniden hesaplar.

> Depo public ise fotoğraflar herkese açık olur; yalnızca izin veren gönüllülerin fotoğraflarını yükleyin.

## Temel Özellikler

- Kamera görüntüsü veya seçilen resim `PictureBox` içinde gösterilir. (**Görüntü Seç** yalnızca kayıtlı kişileri bir resimde *tanımak* içindir; kişi kaydı eklemez.)
- **Kamera Başlat / Durdur** ve **Görüntü Seç** işlevleri.
- Algılanan her yüz dikdörtgenle, 5 yüz noktası sarı noktalarla işaretlenir.
- Tahmin edilen etiket ve **güven skoru** (kosinüs benzerliği %), ayrıca ikinci en yakın kişi ve algılama güveni listede gösterilir.
  - Yeşil: tanındı · Turuncu: bilinmiyor (eşik altı) · Mavi: veritabanı boş
- Benzerlik eşiği arayüzden ayarlanabilir.
- Kamera açılamazsa, kameradan görüntü gelmezse veya model dosyası bulunamazsa kullanıcıya hata mesajı verilir.

### İsteğe Bağlı Geliştirmeler (yapıldı)

- **Algılanan yüzleri ayrı klasöre kaydetme** (`Belgeler\YMH219-FaceRecognition\detected\<tarih>\`, saniyede en fazla 1).
- **Birden fazla yüzü aynı karede işaretleme ve tanıma.**
- **Eğitim/veri ekleme ekranı**: 10 açılı kayıt sihirbazı (çekim → analiz → etiket), poz yönlendirmesi, fotoğraf silme/yeniden çekme, analiz raporu, JSON yüz veritabanı, kişi/tüm kayıt silme.

## Proje Yapısı ve Sınıf Tasarımı

```
FaceRecognition/
├── Program.cs
├── MainForm.cs                    Ana ekran: kamera, tanıma, çizim, kişi listesi
├── EnrollmentForm.cs              Kayıt sihirbazı: 1) 10 açıdan çekim  2) analiz  3) etiket atama
├── FaceData/                      Kayıtlı kişilerin fotoğrafları (GitHub'a yüklenir)
├── Models/                        YuNet ve SFace ONNX modelleri
├── Enrollment/
│   ├── CaptureStep.cs             10 adımın talimatları, dosya adları ve poz kontrolleri
│   ├── EnrollmentSession.cs       Kayıt durumu: yuvalar, çekim, silme, kırpma  (+ CapturedPhoto)
│   └── EnrollmentAnalysis.cs      10 fotoğrafın analizi: aynı kişi mi, uyumsuz fotoğraflar, mevcut kayıt kontrolü
└── Vision/
    ├── CameraService.cs           VideoCapture: başlat / kare oku / durdur
    ├── YuNetFaceDetector.cs       YuNet ile yüz + 5 nokta algılama  (+ FaceDetection)
    ├── HeadPose.cs                5 noktadan baş pozu (sağa/sola, yatık, yukarı/aşağı)
    ├── SFaceEmbedder.cs           Hizalama ve 128 boyutlu vektör çıkarma, kosinüs benzerliği
    ├── FaceDatabase.cs            faces_db.json veritabanı: yükleme, eşitleme, kaydetme, silme, tanıma
    ├── FaceDataStore.cs           FaceData klasörünü bulma, kişi kaydetme/silme
    ├── FaceAnalyzer.cs            Algılama → hizalama → vektör → tanıma zinciri  (+ DetectedFace)
    ├── ModelPaths.cs              Model dosyalarını bulma (Türkçe karakterli yol çözümü)
    ├── ImageIO.cs                 Türkçe karakterli yollarda güvenli resim okuma/yazma
    └── VisionException.cs         Kullanıcıya gösterilecek hata türü
```

- Görüntü işleme sınıfları arayüzden bağımsızdır; form yalnızca sonuçları çizer.
- OpenCV nesneleri (`Mat`, `VideoCapture`, `Net`, `FaceDetectorYN`) `IDisposable` ile serbest bırakılır.
- Etiketler GDI+ ile çizilir, böylece Türkçe karakterler doğru görünür.

## Ekran Görüntüleri

| Yüz algılama | Tanıma |
|---|---|
| ![Algılama](docs/screenshots/algilama.png) | ![Tanıma](docs/screenshots/tanima.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- SFace modeli ~38 MB'tır ve depoya dahildir.
- Poz kontrolü 5 yüz noktasından yapılan kaba bir tahmindir; yalnızca yol gösterir, çekimi engellemez.
- Çok karanlık ortamda veya yüz kameraya çok yandan bakarken algılama/tanıma zayıflar.
- Benzer görünen kişilerde eşiği yükseltmek (ör. 0.45–0.50) yanlış tanımayı azaltır.
- Yerel OpenCV dosyaları x64 içindir; proje x64 olarak derlenir.
- YuNet ve SFace modelleri OpenCV Model Zoo'dan alınmıştır (açık kaynak lisanslı).

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Eren Alptekin
- **Öğrenci No:** 250541064
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
