using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Yüz veritabanı: kayıtlı kişileri ve her fotoğrafın SFace yüz vektörünü tutar.
    /// Kalıcı olarak FaceData\faces_db.json dosyasına yazılır (fotoğraflarla birlikte GitHub'a yüklenir).
    ///
    /// Açılışta: veritabanı dosyası VARSA kayıtlar ondan okunur (hızlı) ve klasörle eşitlenir;
    ///           YOKSA klasördeki fotoğraflardan vektörler hesaplanıp dosya oluşturulur.
    /// Silme:    kişi hem veritabanından hem de klasöründen (10 fotoğrafıyla) birlikte silinir.
    /// </summary>
    public class FaceDatabase
    {
        public const string FileName = "faces_db.json";

        /// <summary>Bir kişinin skoru, o kişinin en benzer N fotoğrafının ortalamasıdır (tek bir kötü fotoğrafa karşı dayanıklı).</summary>
        private const int TopK = 3;

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions { WriteIndented = true };

        private readonly FaceDataStore _store;
        private readonly Dictionary<string, PersonRecord> _people =
            new Dictionary<string, PersonRecord>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Kosinüs benzerlik eşiği. OpenCV'nin SFace için önerdiği değer 0.363'tür.</summary>
        public double Threshold { get; set; }

        public FaceDatabase(FaceDataStore store)
        {
            _store = store;
            Threshold = 0.40;
        }

        public string DatabaseFile
        {
            get { return Path.Combine(_store.Root, FileName); }
        }

        public bool IsEmpty
        {
            get { return _people.Count == 0; }
        }

        public int PersonCount
        {
            get { return _people.Count; }
        }

        /// <summary>Kayıtlı kişiler ve fotoğraf sayıları (ada göre sıralı).</summary>
        public List<KeyValuePair<string, int>> GetPeople()
        {
            return _people.Values
                .OrderBy(p => p.Name)
                .Select(p => new KeyValuePair<string, int>(p.Name, p.Photos.Count))
                .ToList();
        }

        // ======================= Yükleme =======================

        /// <summary>
        /// Veritabanını yükler. extractor: bir fotoğraftan yüz vektörü çıkaran fonksiyon (yüz yoksa null).
        /// Dönen metin kullanıcıya gösterilecek kısa özettir.
        /// </summary>
        public string Load(Func<Mat, float[]> extractor)
        {
            _people.Clear();

            if (!File.Exists(DatabaseFile))
            {
                int skipped;
                RebuildFromPhotos(extractor, out skipped);
                return "Veritabanı dosyası yoktu; " + _people.Count + " kişi fotoğraflardan oluşturuldu.";
            }

            try
            {
                DatabaseFileModel model = JsonSerializer.Deserialize<DatabaseFileModel>(
                    File.ReadAllText(DatabaseFile, Encoding.UTF8), JsonOptions);
                if (model != null && model.People != null)
                    foreach (PersonRecord p in model.People)
                        if (p != null && !string.IsNullOrWhiteSpace(p.Name) && p.Photos != null)
                            _people[p.Name] = p;
            }
            catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException)
            {
                int skipped;
                RebuildFromPhotos(extractor, out skipped);
                return "Veritabanı dosyası okunamadı (" + ex.Message + "); fotoğraflardan yeniden oluşturuldu.";
            }

            int changes = SyncWithFolder(extractor);
            if (changes > 0)
                Save();
            return "Veritabanı yüklendi: " + _people.Count + " kişi" + (changes > 0 ? " (klasörle eşitlendi)" : "") + ".";
        }

        /// <summary>
        /// Veritabanını klasörle eşitler: klasörü silinmiş kişiyi / dosyası silinmiş fotoğrafı veritabanından çıkarır,
        /// klasörde olup veritabanında olmayan fotoğrafları ekler. Yapılan değişiklik sayısını döndürür.
        /// </summary>
        private int SyncWithFolder(Func<Mat, float[]> extractor)
        {
            int changes = 0;

            foreach (string name in _people.Keys.ToList())
            {
                PersonRecord person = _people[name];
                string folder = _store.GetPersonFolder(name);
                changes += person.Photos.RemoveAll(ph => ph.Feature == null || ph.Feature.Length == 0 ||
                                                         !File.Exists(Path.Combine(folder, ph.File)));
                if (person.Photos.Count == 0)
                {
                    _people.Remove(name);
                    changes++;
                }
            }

            foreach (KeyValuePair<string, int> folderPerson in _store.GetPeople())
            {
                PersonRecord person;
                if (!_people.TryGetValue(folderPerson.Key, out person))
                    person = new PersonRecord { Name = folderPerson.Key, CreatedAt = DateTime.Now, Photos = new List<PhotoRecord>() };

                foreach (string file in _store.GetPhotoFiles(folderPerson.Key))
                {
                    string fileName = Path.GetFileName(file);
                    if (person.Photos.Any(ph => string.Equals(ph.File, fileName, StringComparison.OrdinalIgnoreCase)))
                        continue;

                    float[] feature = ExtractFromFile(file, extractor);
                    if (feature == null) continue;
                    person.Photos.Add(new PhotoRecord { File = fileName, Feature = feature });
                    changes++;
                }

                if (person.Photos.Count > 0)
                    _people[person.Name] = person;
            }
            return changes;
        }

        /// <summary>Veritabanını tamamen sıfırlayıp tüm vektörleri klasördeki fotoğraflardan yeniden hesaplar.</summary>
        public int RebuildFromPhotos(Func<Mat, float[]> extractor, out int skipped)
        {
            _people.Clear();
            skipped = 0;

            foreach (KeyValuePair<string, int> folderPerson in _store.GetPeople())
            {
                var person = new PersonRecord { Name = folderPerson.Key, CreatedAt = DateTime.Now, Photos = new List<PhotoRecord>() };
                foreach (string file in _store.GetPhotoFiles(folderPerson.Key))
                {
                    float[] feature = ExtractFromFile(file, extractor);
                    if (feature == null) { skipped++; continue; }
                    person.Photos.Add(new PhotoRecord { File = Path.GetFileName(file), Feature = feature });
                }
                if (person.Photos.Count > 0)
                    _people[person.Name] = person;
            }

            Save();
            return _people.Count;
        }

        private static float[] ExtractFromFile(string file, Func<Mat, float[]> extractor)
        {
            try
            {
                using (Mat img = ImageIO.Read(file, ImreadModes.Color))
                    return extractor(img);
            }
            catch (VisionException)
            {
                return null; // Bozuk dosya atlanır
            }
        }

        // ======================= Ekleme / silme =======================

        /// <summary>
        /// Çekilip analiz edilen yüz verisine etiket atar: bekleme klasöründeki fotoğraflar etiket adlı klasöre taşınır,
        /// yüz vektörleri veritabanına yazılır. Aynı etiket varsa eski kayıt (fotoğrafları ve vektörleriyle) değiştirilir.
        /// photos: (dosya adı, çekim anında hesaplanan yüz vektörü)
        /// </summary>
        public void AssignLabel(string name, IList<Tuple<string, float[]>> photos)
        {
            name = ValidateLabel(name);

            _people.Remove(name);
            _store.CommitPending(name);

            _people[name] = new PersonRecord
            {
                Name = name,
                CreatedAt = DateTime.Now,
                Photos = photos.Where(p => p.Item2 != null)
                               .Select(p => new PhotoRecord { File = p.Item1, Feature = p.Item2 })
                               .ToList()
            };
            Save();
        }

        public bool Contains(string name)
        {
            return _people.ContainsKey(name) || _store.PersonExists(name);
        }

        /// <summary>Kişiyi veritabanından ve klasöründen (tüm fotoğraflarıyla) siler.</summary>
        public void DeletePerson(string name)
        {
            _store.DeletePerson(name);  // Önce dosyalar: silinemezse veritabanı da değişmez
            _people.Remove(name);
            Save();
        }

        /// <summary>Tüm kişileri veritabanından ve klasörden siler.</summary>
        public int DeleteAll()
        {
            var names = _store.GetPeople().Select(p => p.Key).Union(_people.Keys, StringComparer.OrdinalIgnoreCase).ToList();
            foreach (string name in names)
                _store.DeletePerson(name);
            _people.Clear();
            Save();
            return names.Count;
        }

        /// <summary>Veritabanını dosyaya yazar (önce geçici dosyaya, sonra yerine koyarak).</summary>
        private void Save()
        {
            var model = new DatabaseFileModel
            {
                Version = 1,
                Model = SFaceEmbedder.ModelFile,
                UpdatedAt = DateTime.Now,
                People = _people.Values.OrderBy(p => p.Name).ToList()
            };

            string temp = DatabaseFile + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(model, JsonOptions), new UTF8Encoding(false));
            File.Copy(temp, DatabaseFile, true);
            File.Delete(temp);
        }

        // ======================= Tanıma =======================

        /// <summary>Vektörü tüm kayıtlı kişilerle karşılaştırır ve en benzerini döndürür.</summary>
        public RecognitionResult Identify(float[] feature)
        {
            if (feature == null || _people.Count == 0)
                return RecognitionResult.NotAvailable;

            string bestLabel = null, secondLabel = null;
            double best = double.MinValue, second = double.MinValue;

            foreach (PersonRecord person in _people.Values)
            {
                if (person.Photos.Count == 0) continue;
                double score = person.Photos
                    .Select(ph => SFaceEmbedder.CosineSimilarity(feature, ph.Feature))
                    .OrderByDescending(s => s)
                    .Take(TopK)
                    .Average();

                if (score > best)
                {
                    second = best; secondLabel = bestLabel;
                    best = score; bestLabel = person.Name;
                }
                else if (score > second)
                {
                    second = score; secondLabel = person.Name;
                }
            }

            return new RecognitionResult(bestLabel, best, best >= Threshold,
                secondLabel, secondLabel == null ? double.NaN : second);
        }

        public static string ValidateLabel(string label)
        {
            if (string.IsNullOrWhiteSpace(label))
                throw new VisionException("Etiket (kişi adı) boş olamaz.");

            label = label.Trim();
            if (label.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new VisionException("Etiket şu karakterleri içeremez: \\ / : * ? \" < > |");
            if (label.Length > 30)
                throw new VisionException("Etiket en fazla 30 karakter olabilir.");
            return label;
        }
    }

    // ======================= Veritabanı dosyası modeli (faces_db.json) =======================

    public class DatabaseFileModel
    {
        public int Version { get; set; }
        public string Model { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<PersonRecord> People { get; set; }
    }

    public class PersonRecord
    {
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<PhotoRecord> Photos { get; set; }
    }

    public class PhotoRecord
    {
        /// <summary>Kişi klasöründeki dosya adı (ör. 01_duz.png).</summary>
        public string File { get; set; }

        /// <summary>128 boyutlu SFace yüz vektörü.</summary>
        public float[] Feature { get; set; }
    }

    /// <summary>Tek bir yüz için tanıma sonucu.</summary>
    public class RecognitionResult
    {
        public static readonly RecognitionResult NotAvailable = new RecognitionResult(null, double.NaN, false, null, double.NaN);

        public string Label { get; private set; }

        /// <summary>Kosinüs benzerliği (-1..1). NaN: veritabanı boş veya tanıma kapalı.</summary>
        public double Similarity { get; private set; }

        public bool IsKnown { get; private set; }

        /// <summary>İkinci en benzer kişi (karışıklık durumunu görmek için).</summary>
        public string SecondLabel { get; private set; }
        public double SecondSimilarity { get; private set; }

        public RecognitionResult(string label, double similarity, bool isKnown, string secondLabel, double secondSimilarity)
        {
            Label = label;
            Similarity = similarity;
            IsKnown = isKnown;
            SecondLabel = secondLabel;
            SecondSimilarity = secondSimilarity;
        }

        public bool HasResult
        {
            get { return !double.IsNaN(Similarity); }
        }

        /// <summary>Gösterim için benzerlik yüzdesi (0-100).</summary>
        public double SimilarityPercent
        {
            get { return HasResult ? Math.Max(0, Math.Min(100, Similarity * 100)) : 0; }
        }

        public string DisplayText
        {
            get
            {
                if (!HasResult)
                    return "Yüz (veritabanı boş / tanıma kapalı)";

                string text = string.Format("{0}  benzerlik %{1:0}", IsKnown ? Label : "Bilinmiyor (en yakın: " + Label + ")", SimilarityPercent);
                if (SecondLabel != null)
                    text += string.Format("  | 2.: {0} %{1:0}", SecondLabel, Math.Max(0, SecondSimilarity * 100));
                return text;
            }
        }
    }
}
