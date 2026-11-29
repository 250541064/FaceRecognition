using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FaceRecognition.Vision;
using OpenCvSharp.Extensions;
using Cv = OpenCvSharp;

namespace FaceRecognition
{
    /// <summary>
    /// Yüz algılama ve tanıma ana formu.
    /// Algılama: YuNet (CNN) · Tanıma: SFace (128 boyutlu yüz vektörü + kosinüs benzerliği).
    /// KAPSAM: Yalnızca ders kapsamında, yerel ve gönüllü örneklerle kullanılmak içindir.
    /// </summary>
    public partial class MainForm : Form
    {
        private const int MaxReadFailures = 30;

        private readonly CameraService _camera = new CameraService();
        private YuNetFaceDetector _detector;
        private SFaceEmbedder _embedder;
        private FaceDatabase _database;
        private FaceAnalyzer _analyzer;
        private readonly FaceDataStore _store = new FaceDataStore();   // Proje içindeki FaceData klasörü

        private List<DetectedFace> _lastFaces = new List<DetectedFace>(); // Son karedeki yüzler
        private Cv.Mat _staticImage;     // Dosyadan seçilen resim (veri değişince yeniden işlenir)
        private int _readFailures;
        private DateTime _lastDetectedSave = DateTime.MinValue;

        // "Algılanan yüzleri kaydet" seçeneği için (proje klasörünü doldurmasın diye Belgeler altında)
        private readonly string _detectedRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "YMH219-FaceRecognition", "detected");

        private static readonly Font LabelFont = new Font("Segoe UI", 11, FontStyle.Bold);

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            _database = new FaceDatabase(_store);
            _database.Threshold = (double)numThreshold.Value;

            try
            {
                Cursor = Cursors.WaitCursor;
                _detector = new YuNetFaceDetector();
                _embedder = new SFaceEmbedder();
                _analyzer = new FaceAnalyzer(_detector, _embedder, _database);
            }
            catch (VisionException ex)
            {
                MessageBox.Show(ex.Message + "\n\nYüz algılama/tanıma devre dışı; görüntüler işaretlenmeden gösterilecek.",
                    "Model Dosyası Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                grpTrain.Enabled = false;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            LoadDatabase();
            if (_analyzer == null)
                SetStatus("Uyarı: Yüz modelleri yüklenemedi.");
            else if (_database.IsEmpty)
                SetStatus("Hazır. '+ Yeni Kişi Kaydet' ile 10 açıdan fotoğraf çekerek kişi ekleyin. Kayıt yeri: " + _store.Root);
        }

        // =================== Kamera ve görüntü kaynağı ===================

        private void btnCameraStart_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                DisposeStaticImage();
                _camera.Start((int)numCamera.Value);
                _readFailures = 0;
                frameTimer.Start();
                SetCameraUi(true);
                SetStatus("Kamera açık.");
            }
            catch (VisionException ex)
            {
                MessageBox.Show(ex.Message, "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Kamera açılamadı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("OpenCV kamera başlatılırken hata oluştu:\n" + ex.Message, "Kamera Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnCameraStop_Click(object sender, EventArgs e)
        {
            StopCamera();
            SetStatus("Kamera durduruldu.");
        }

        private void StopCamera()
        {
            frameTimer.Stop();
            _camera.Stop();
            SetCameraUi(false);
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
                return;

            StopCamera();
            try
            {
                Cv.Mat image = ImageIO.Read(openFileDialog.FileName, Cv.ImreadModes.Color);
                DisposeStaticImage();
                _staticImage = image;
                ProcessAndShow(_staticImage);
                SetStatus("Görüntü yüklendi: " + Path.GetFileName(openFileDialog.FileName) +
                          " — " + _lastFaces.Count + " yüz bulundu.");
            }
            catch (VisionException ex)
            {
                MessageBox.Show(ex.Message, "Görüntü Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frameTimer_Tick(object sender, EventArgs e)
        {
            using (Cv.Mat frame = _camera.ReadFrame())
            {
                if (frame == null)
                {
                    _readFailures++;
                    if (_readFailures >= MaxReadFailures)
                    {
                        StopCamera();
                        MessageBox.Show("Kameradan görüntü alınamıyor. Kamera çıkarılmış veya başka bir uygulama kullanıyor olabilir.",
                            "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }

                _readFailures = 0;
                ProcessAndShow(frame);
            }
        }

        // =================== Görüntü işleme ve çizim ===================

        private void ProcessAndShow(Cv.Mat frame)
        {
            ClearLastFaces();

            if (_analyzer != null)
            {
                try
                {
                    _lastFaces = _analyzer.Analyze(frame, chkRecognize.Checked);
                }
                catch (Exception ex)
                {
                    SetStatus("Görüntü işleme hatası: " + ex.Message);
                }
            }

            SaveDetectedFacesIfNeeded();

            Bitmap bmp = frame.ToBitmap();
            DrawFaces(bmp, _lastFaces);

            Image old = pictureBox.Image;
            pictureBox.Image = bmp;
            if (old != null) old.Dispose();

            UpdateResultList();
        }

        /// <summary>Yüz kutularını, 5 yüz noktasını ve etiketleri GDI+ ile çizer (Türkçe karakterler için).</summary>
        private static void DrawFaces(Bitmap bmp, List<DetectedFace> faces)
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                foreach (DetectedFace face in faces)
                {
                    var r = new Rectangle(face.Bounds.X, face.Bounds.Y, face.Bounds.Width, face.Bounds.Height);
                    RecognitionResult rec = face.Recognition;

                    Color color = !rec.HasResult ? Color.DeepSkyBlue
                                : rec.IsKnown ? Color.LimeGreen : Color.OrangeRed;

                    using (var pen = new Pen(color, 3))
                        g.DrawRectangle(pen, r);

                    // Yüz noktaları (gözler, burun, ağız köşeleri)
                    using (var dot = new SolidBrush(Color.Yellow))
                        foreach (Cv.Point2f p in face.Detection.Landmarks)
                            g.FillEllipse(dot, p.X - 2.5f, p.Y - 2.5f, 5, 5);

                    string text = !rec.HasResult
                        ? string.Format("Yüz %{0:0}", face.Detection.Score * 100)
                        : (rec.IsKnown ? rec.Label : "Bilinmiyor") + string.Format(" %{0:0}", rec.SimilarityPercent);

                    SizeF size = g.MeasureString(text, LabelFont);
                    float y = Math.Max(0, r.Y - size.Height - 2);
                    using (var bg = new SolidBrush(Color.FromArgb(180, color)))
                        g.FillRectangle(bg, r.X, y, size.Width + 6, size.Height + 2);
                    g.DrawString(text, LabelFont, Brushes.White, r.X + 3, y + 1);
                }
            }
        }

        private void UpdateResultList()
        {
            string[] lines = _lastFaces.Count == 0
                ? new[] { "Yüz bulunamadı" }
                : _lastFaces.Select((f, i) => string.Format("{0}. {1}  (algılama %{2:0})",
                    i + 1, f.Recognition.DisplayText, f.Detection.Score * 100)).ToArray();

            // Liste değişmediyse yeniden çizme (titremeyi önler)
            if (lstResults.Items.Count == lines.Length &&
                lstResults.Items.Cast<string>().SequenceEqual(lines))
                return;

            lstResults.BeginUpdate();
            lstResults.Items.Clear();
            lstResults.Items.AddRange(lines);
            lstResults.EndUpdate();
        }

        /// <summary>İsteğe bağlı: algılanan yüzleri tarih klasörüne kaydeder (saniyede en fazla bir kez).</summary>
        private void SaveDetectedFacesIfNeeded()
        {
            if (!chkSaveDetected.Checked || _lastFaces.Count == 0)
                return;
            if ((DateTime.Now - _lastDetectedSave).TotalSeconds < 1)
                return;

            _lastDetectedSave = DateTime.Now;
            string folder = Path.Combine(_detectedRoot, DateTime.Now.ToString("yyyyMMdd"));
            try
            {
                for (int i = 0; i < _lastFaces.Count; i++)
                {
                    if (_lastFaces[i].AlignedFace == null) continue;
                    RecognitionResult rec = _lastFaces[i].Recognition;
                    string tag = rec.IsKnown ? rec.Label : "bilinmiyor";
                    string file = Path.Combine(folder, DateTime.Now.ToString("HHmmss_fff") + "_" + i + "_" + tag + ".png");
                    ImageIO.WritePng(file, _lastFaces[i].AlignedFace);
                }
            }
            catch (Exception ex)
            {
                chkSaveDetected.Checked = false;
                MessageBox.Show("Algılanan yüzler kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =================== Eğitim / veri ekleme ===================

        /// <summary>
        /// 10 açılı kayıt sihirbazını açar. Fotoğraflar canlı kameradan çekilir; kaydedilince
        /// fotoğraflar FaceData klasörüne, yüz vektörleri veritabanına yazılır ve tanıma hemen başlar.
        /// </summary>
        private void btnEnroll_Click(object sender, EventArgs e)
        {
            if (_analyzer == null)
                return;

            frameTimer.Stop(); // Kamera kayıt penceresine devredilir
            DisposeStaticImage();

            string saved = null;
            using (var form = new EnrollmentForm(_camera, (int)numCamera.Value, _analyzer, _database, _store))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    saved = form.SavedName;
            }

            RefreshLabelList();
            if (saved != null)
                SetStatus("'" + saved + "' kaydedildi (" + GetPhotoCount(saved) + " fotoğraf) ve tanımlandı. " +
                          "Konum: " + _store.GetPersonFolder(saved));

            // Kayıt penceresi kamerayı açık bırakır; tanıma burada devam eder
            if (_camera.IsRunning)
            {
                _readFailures = 0;
                frameTimer.Start();
            }
            SetCameraUi(_camera.IsRunning);
        }

        /// <summary>Veritabanını sıfırlayıp FaceData klasöründeki fotoğraflardan yeniden oluşturur.</summary>
        private void btnTrain_Click(object sender, EventArgs e)
        {
            if (_analyzer == null) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                int skipped;
                int count = _database.RebuildFromPhotos(_analyzer.ExtractFromPhoto, out skipped);
                RefreshLabelList();
                ReprocessStaticImage();
                SetStatus("Veritabanı fotoğraflardan yeniden oluşturuldu: " + count + " kişi" +
                          (skipped > 0 ? " (" + skipped + " fotoğrafta yüz bulunamadı)" : "") + ".");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı oluşturulamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>Seçili kişiyi tüm fotoğraflarıyla klasörden ve veritabanından siler.</summary>
        private void btnDeleteLabel_Click(object sender, EventArgs e)
        {
            var item = lstLabels.SelectedItem as LabelItem;
            if (item == null)
            {
                MessageBox.Show("Listeden silinecek kişiyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("'" + item.Name + "' silinsin mi?\n\n" +
                                "• " + item.Count + " fotoğrafı ve klasörü (FaceData\\" + item.Name + ")\n" +
                                "• Veritabanı kaydı (" + FaceDatabase.FileName + ")\n\nBu işlem geri alınamaz.",
                    "Kişiyi Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                _database.DeletePerson(item.Name);
                SetStatus("'" + item.Name + "' fotoğrafları ve veritabanı kaydıyla birlikte silindi.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Silinemedi (dosya başka bir programda açık olabilir): " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            RefreshLabelList();
            ReprocessStaticImage();
        }

        /// <summary>Tüm kişileri klasörden ve veritabanından siler.</summary>
        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            if (_database.IsEmpty && _store.GetPeople().Count == 0)
            {
                MessageBox.Show("Silinecek kayıt yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("TÜM kişilerin fotoğrafları ve veritabanı kayıtları silinsin mi?\nBu işlem geri alınamaz.",
                    "Tüm Kayıtları Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                int n = _database.DeleteAll();
                SetStatus(n + " kişinin tüm fotoğrafları ve veritabanı kayıtları silindi.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Bazı kayıtlar silinemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            RefreshLabelList();
            ReprocessStaticImage();
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(_store.Root);
                Process.Start(new ProcessStartInfo("explorer.exe", "\"" + _store.Root + "\"") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klasör açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void numThreshold_ValueChanged(object sender, EventArgs e)
        {
            if (_database != null)
            {
                _database.Threshold = (double)numThreshold.Value;
                ReprocessStaticImage();
            }
        }

        /// <summary>Açılışta veritabanını yükler (dosya yoksa fotoğraflardan oluşturur).</summary>
        private void LoadDatabase()
        {
            if (_analyzer == null)
            {
                RefreshLabelList();
                return;
            }
            try
            {
                Cursor = Cursors.WaitCursor;
                SetStatus(_database.Load(_analyzer.ExtractFromPhoto));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            RefreshLabelList();
        }

        private void RefreshLabelList()
        {
            if (_database == null) return;
            lstLabels.BeginUpdate();
            lstLabels.Items.Clear();
            foreach (KeyValuePair<string, int> pair in _database.GetPeople())
                lstLabels.Items.Add(new LabelItem(pair.Key, pair.Value));
            lstLabels.EndUpdate();
        }

        // =================== Yardımcılar ===================

        private int GetPhotoCount(string name)
        {
            return _store.GetPhotoFiles(name).Length;
        }

        private void ReprocessStaticImage()
        {
            if (_staticImage != null && !_camera.IsRunning)
                ProcessAndShow(_staticImage);
        }

        private void SetCameraUi(bool running)
        {
            btnCameraStart.Enabled = !running;
            btnCameraStop.Enabled = running;
            numCamera.Enabled = !running;
        }

        private void SetStatus(string text)
        {
            lblStatus.Text = text;
        }

        private void ClearLastFaces()
        {
            foreach (DetectedFace f in _lastFaces)
                f.Dispose();
            _lastFaces = new List<DetectedFace>();
        }

        private void DisposeStaticImage()
        {
            if (_staticImage != null)
            {
                _staticImage.Dispose();
                _staticImage = null;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
            ClearLastFaces();
            DisposeStaticImage();
            if (_detector != null) _detector.Dispose();
            if (_embedder != null) _embedder.Dispose();
        }

        /// <summary>Etiket listesinde "Ad (örnek sayısı)" göstermek için.</summary>
        private class LabelItem
        {
            public string Name { get; private set; }
            public int Count { get; private set; }

            public LabelItem(string name, int count)
            {
                Name = name;
                Count = count;
            }

            public override string ToString()
            {
                return Name + "  (" + Count + "/10 fotoğraf)";
            }
        }
    }
}
