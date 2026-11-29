# FaceData — Kayıtlı Yüz Fotoğrafları

Uygulamadaki **+ Yeni Kişi Kaydet** sihirbazı ile kameradan çekilen fotoğraflar önce `.yeni_kayit/` klasörüne kaydedilir; analizden sonra etiket atanınca `<Kişi Adı>/` klasörüne taşınır:

```
FaceData/
├── faces_db.json      ← yüz veritabanı (kişiler + 128 boyutlu yüz vektörleri)
└── <Kişi Adı>/
    ├── 01_duz.png
    ├── 02_sag_hafif.png
    ├── 03_sag_fazla.png
    ├── 04_sol_hafif.png
    ├── 05_sol_fazla.png
    ├── 06_yukari.png
    ├── 07_asagi.png
    ├── 08_sag_yatik.png
    ├── 09_sol_yatik.png
    └── 10_gulumseme.png
```

- Her fotoğraf yüz ve çevresini içeren 256×256 PNG'dir.
- Fotoğraflar yalnızca uygulamadaki canlı kamera ile çekilir.
- `.yeni_kayit/` etiketlenmemiş geçici kayıttır; `.gitignore` ile GitHub'a yüklenmez.
- Açılışta `faces_db.json` varsa ondan okunur ve klasörle eşitlenir; yoksa fotoğraflardan oluşturulur.
- **Seçili Kişiyi Sil** / **Tüm Kayıtları Sil** fotoğrafları ve veritabanı kaydını birlikte siler. Bu klasörden elle silinen kişi de bir sonraki açılışta veritabanından çıkarılır.
- Bu klasör git ile depoya eklenir. Depo public ise fotoğraflar herkese açık olur; yalnızca **izin veren gönüllülerin** fotoğraflarını yükleyin.
