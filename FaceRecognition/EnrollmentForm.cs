using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FaceRecognition.Enrollment;
using FaceRecognition.Vision;
using OpenCvSharp.Extensions;
using Cv = OpenCvSharp;

namespace FaceRecognition
{
    /// <summary>
    /// Yeni yüz kaydı sihirbazı. Üç aşama:
    ///  1) FOTOĞRAF: Kullanıcıdan 10 farklı açı istenir; her fotoğraf canlı kameradan çekilir ve hemen
    ///     FaceData\.yeni_kayit klasörüne kaydedilir. Beğenilmeyen fotoğraf silinip yeniden çekilebilir.
    ///  2) ANALİZ: 10 fotoğrafın yüz vektörleri karşılaştırılır (hepsi aynı kişi mi, kalite, zaten kayıtlı mı).
    ///  3) ETİKET: Analizi geçen yüz verisine etiket (kişi adı) atanır; fotoğraflar FaceData\&lt;etiket&gt;
    ///     klasörüne taşınır ve vektörler faces_db.json veritabanına yazılır.
    /// Pencere kapanınca ana ekran canlı tanımaya döner; bu kişi kadraja girince etiketi görünür.
    /// </summary>
    public partial class EnrollmentForm : Form
    {
        private enum Phase { Capturing, Analyzed }

        private readonly CameraService _camera;
        private readonly int _cameraIndex;
        private readonly FaceAnalyzer _analyzer;
        private readonly FaceDatabase _database;
        private readonly FaceDataStore _store;
        private readonly EnrollmentSession _session = new EnrollmentSession();

        private Phase _phase = Phase.Capturing;
        private EnrollmentAnalysis _analysis;
        private Cv.Mat _lastFrame;
        private List<DetectedFace> _lastFaces = new List<DetectedFace>();
        private DateTime _flashUntil = DateTime.MinValue;
        private bool _updatingList;
        private bool _saved;

        private static readonly Font BannerFont = new Font("Segoe UI", 16, FontStyle.Bold);
        private static readonly Font ReportTitleFont = new Font("Segoe UI", 15, FontStyle.Bold);
        private static readonly Font ReportFont = new Font("Segoe UI", 9, FontStyle.Bold);
        private static readonly Font ReportTextFont = new Font("Segoe UI", 10.5f, FontStyle.Regular);

        /// <summary>Atanan etiket (DialogResult.OK ise).</summary>
        public string SavedName { get; private set; }

        public EnrollmentForm(CameraService camera, int cameraIndex, FaceAnalyzer analyzer,
                              FaceDatabase database, FaceDataStore store)
        {
            InitializeComponent();
            _camera = camera;
            _cameraIndex = cameraIndex;
            _analyzer = analyzer;
            _database = database;
            _store = store;
        }

        private void EnrollmentForm_Load(object sender, EventArgs e)
        {
            // Önceki yarım kalmış kayıt varsa temizle
            try { _store.ClearPending(); } catch (IOException) { }

            for (int i = 0; i < CaptureStep.Count; i++)
                lvPhotos.Items.Add(new ListViewItem(CaptureStep.All[i].ShortName));

            RefreshPhotoList();
            EnterCapturePhase();

            try
            {
                if (!_camera.IsRunning)
                    _camera.Start(_cameraIndex);
                frameTimer.Start();
            }
            catch (VisionException ex)
            {
                MessageBox.Show(ex.Message + "\n\nYüz kaydı için kamera gereklidir.",
                    "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnCapture.Enabled = false;
            }
            ActiveControl = btnCapture;
        }

        // =====================================================================
        //  1. AŞAMA: FOTOĞRAF ÇEKİMİ
        // =====================================================================

        private void EnterCapturePhase()
        {
            _phase = Phase.Capturing;
            _analysis = null;
            grpLabel.Enabled = false;
            btnSave.Enabled = false;
            btnCapture.Enabled = true;
            btnDeletePhoto.Enabled = true;
            btnAnalyze.Enabled = _session.IsComplete;
            lblPhase.Text = "1. Aşama: 10 farklı açıdan fotoğraf çekin (" + _session.CapturedCount + "/" + CaptureStep.Count + ")";
            lblPhase.ForeColor = Color.SteelBlue;
            UpdateStepUi();
            if (_camera.IsRunning) frameTimer.Start();
        }

        private void frameTimer_Tick(object sender, EventArgs e)
        {
            Cv.Mat frame = _camera.ReadFrame();
            if (frame == null)
                return;

            ClearLastFrame();
            _lastFrame = frame;

            try
            {
                _lastFaces = _analyzer.Analyze(frame, false);
            }
            catch (Exception ex)
            {
                lblInfo.Text = "Görüntü işleme hatası: " + ex.Message;
            }

            ShowLiveFrame();
        }

        /// <summary>Kareyi ayna gibi gösterir; yüz kutusu, noktalar ve adım talimatı çizilir.</summary>
        private void ShowLiveFrame()
        {
            CaptureStep step = CaptureStep.All[_session.CurrentStep];
            DetectedFace face = GetMainFace();
            bool poseOk = false;

            Bitmap bmp = _lastFrame.ToBitmap();
            bmp.RotateFlip(RotateFlipType.RotateNoneFlipX); // Ayna görüntüsü
            int w = bmp.Width;

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                foreach (DetectedFace f in _lastFaces)
                {
                    bool isMain = f == face;
                    bool ok = isMain && f.IsGoodForEnrollment &&
                              step.Matches(f.Pose.RelativeTo(_session.ReferencePose));
                    if (isMain) poseOk = ok;

                    Color color = !isMain ? Color.Gray : ok ? Color.LimeGreen : Color.Orange;
                    var r = new Rectangle(w - f.Bounds.X - f.Bounds.Width, f.Bounds.Y, f.Bounds.Width, f.Bounds.Height);
                    using (var pen = new Pen(color, 3))
                        g.DrawRectangle(pen, r);
                    using (var dot = new SolidBrush(Color.Yellow))
                        foreach (Cv.Point2f p in f.Detection.Landmarks)
                            g.FillEllipse(dot, w - p.X - 2.5f, p.Y - 2.5f, 5, 5);
                }

                string banner = "Fotoğraf " + (step.Index + 1) + "/" + CaptureStep.Count + ": " + step.Instruction;
                using (var bg = new SolidBrush(Color.FromArgb(160, 0, 0, 0)))
                    g.FillRectangle(bg, 0, 0, w, 40);
                g.DrawString(banner, BannerFont, Brushes.White, 10, 6);

                if (DateTime.Now < _flashUntil)
                    using (var flash = new SolidBrush(Color.FromArgb(150, 255, 255, 255)))
                        g.FillRectangle(flash, 0, 0, w, bmp.Height);
            }

            SetPicture(bmp);
            UpdatePoseHint(face, poseOk);
        }

        private void UpdatePoseHint(DetectedFace face, bool poseOk)
        {
            if (_lastFaces.Count == 0)
                SetPoseHint("Yüz bulunamadı — kameraya bakın", Color.Firebrick);
            else if (_lastFaces.Count > 1)
                SetPoseHint("Karede birden fazla yüz var — yalnızca kaydedilecek kişi kalmalı", Color.Firebrick);
            else if (!face.IsGoodForEnrollment)
                SetPoseHint("Yüz net değil — biraz yaklaşın, ışığın yüzünüze geldiğinden emin olun", Color.DarkOrange);
            else if (poseOk)
                SetPoseHint("✓ Poz uygun (" + face.Pose.RelativeTo(_session.ReferencePose).Describe() + ") — Space ile çekin", Color.ForestGreen);
            else
                SetPoseHint("Algılanan: " + face.Pose.RelativeTo(_session.ReferencePose).Describe() +
                            " — talimata göre ayarlayın (yine de çekebilirsiniz)", Color.DarkOrange);
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            CapturePhoto();
        }

        /// <summary>Canlı kareden fotoğraf çeker, sistemin bekleme klasörüne kaydeder ve sıradaki açıya geçer.</summary>
        private void CapturePhoto()
        {
            if (_phase != Phase.Capturing || !btnCapture.Enabled || _lastFrame == null)
                return;

            if (_lastFaces.Count == 0)
            {
                Warn("Yüz bulunamadı. Kameraya bakın ve tekrar deneyin.");
                return;
            }
            if (_lastFaces.Count > 1)
            {
                Warn("Karede birden fazla yüz var. Kayıt sırasında yalnızca kaydedilecek kişi görünmeli.");
                return;
            }

            DetectedFace face = GetMainFace();
            if (!face.IsGoodForEnrollment)
            {
                Warn("Yüz net algılanamadı. Kameraya biraz yaklaşın veya ışığı artırın.");
                return;
            }

            CaptureStep step = CaptureStep.All[_session.CurrentStep];
            bool poseOk = step.Matches(face.Pose.RelativeTo(_session.ReferencePose));

            Cv.Mat photo = EnrollmentSession.CropFacePhoto(_lastFrame, face.Bounds);
            try
            {
                _store.SavePendingPhoto(step.FileName, photo); // Sistem fotoğrafı hemen kaydeder
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is VisionException)
            {
                photo.Dispose();
                MessageBox.Show("Fotoğraf kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _session.SetPhoto(step.Index, new CapturedPhoto(photo, (float[])face.Feature.Clone(), face.Pose,
                face.Detection.Score, poseOk));
            _flashUntil = DateTime.Now.AddMilliseconds(150);
            System.Media.SystemSounds.Asterisk.Play();

            RefreshPhotoList();
            EnterCapturePhase();

            if (_session.IsComplete)
            {
                lblInfo.Text = "10 fotoğraf çekildi ve kaydedildi. Şimdi '2. Analiz Et'e basın.";
                ActiveControl = btnAnalyze;
            }
            else
            {
                lblInfo.Text = step.ShortName + " fotoğrafı kaydedildi → " + _store.PendingFolder;
            }
        }

        private void btnDeletePhoto_Click(object sender, EventArgs e)
        {
            DeleteSelectedPhoto();
        }

        private void DeleteSelectedPhoto()
        {
            if (lvPhotos.SelectedIndices.Count == 0)
            {
                Warn("Silmek için sağdaki listeden bir fotoğraf seçin.");
                return;
            }

            int index = lvPhotos.SelectedIndices[0];
            if (_session.GetPhoto(index) == null)
                return;

            try { _store.DeletePendingPhoto(CaptureStep.All[index].FileName); }
            catch (IOException) { }

            _session.RemovePhoto(index);
            RefreshPhotoList();
            EnterCapturePhase(); // Analiz yapılmışsa geçersiz olur; çekime geri dönülür
            lblInfo.Text = "'" + CaptureStep.All[index].ShortName + "' fotoğrafı silindi. Bu açıyı yeniden çekin.";
        }

        private void lvPhotos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updatingList || lvPhotos.SelectedIndices.Count == 0)
                return;

            // Bir yuvaya tıklamak o açıyı hedef yapar (doluysa yeniden çekilir)
            _session.CurrentStep = lvPhotos.SelectedIndices[0];
            if (_phase == Phase.Analyzed)
                EnterCapturePhase();
            UpdateStepUi();
        }

        // =====================================================================
        //  2. AŞAMA: ANALİZ
        // =====================================================================

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (!_session.IsComplete)
            {
                Warn("Analiz için 10 fotoğrafın hepsi çekilmelidir (" + _session.CapturedCount + "/10).");
                return;
            }

            frameTimer.Stop();
            _analysis = EnrollmentAnalysis.Run(_session, _database);
            ShowAnalysisReport(_analysis);
            MarkOutliersInList(_analysis);

            if (!_analysis.IsOk)
            {
                lblPhase.Text = "2. Aşama: Analiz — " + _analysis.OutlierCount + " fotoğraf uyumsuz";
                lblPhase.ForeColor = Color.Firebrick;
                lblStepTitle.Text = "Kırmızı işaretli fotoğrafları seçip yeniden çekin";
                SetPoseHint("Bu fotoğraflar diğerleriyle aynı kişiye ait görünmüyor veya yüz okunamadı.", Color.Firebrick);
                lblInfo.Text = "Listeden fotoğrafı seçin → kamera açılır → yeniden çekin → tekrar 'Analiz Et'.";
                _phase = Phase.Analyzed;
                grpLabel.Enabled = false;
                btnSave.Enabled = false;
                return;
            }

            // Analiz başarılı → 3. aşama: etiket iste
            _phase = Phase.Analyzed;
            lblPhase.Text = "3. Aşama: Analiz başarılı ✓ — yüz verisine etiket atayın";
            lblPhase.ForeColor = Color.ForestGreen;
            lblStepTitle.Text = "Analiz tamamlandı: 10 fotoğraf aynı kişiye ait";
            SetPoseHint(string.Format("Ortalama benzerlik %{0:0}, en düşük eşleşme %{1:0}",
                _analysis.AverageSimilarity * 100, _analysis.MinPairSimilarity * 100), Color.ForestGreen);

            if (_analysis.ExistingMatch != null)
            {
                txtName.Text = _analysis.ExistingMatch;
                lblInfo.Text = string.Format("Bu yüz veritabanında '{0}' olarak kayıtlı görünüyor (%{1:0}). " +
                    "Aynı etiketi verirseniz eski kayıt yenisiyle değiştirilir.", _analysis.ExistingMatch, _analysis.ExistingSimilarity * 100);
            }
            else
            {
                lblInfo.Text = "Sağ alttaki kutuya kişinin adını yazıp 'Etiketi Ata ve Kaydet'e basın.";
            }

            btnCapture.Enabled = false;
            grpLabel.Enabled = true;
            btnSave.Enabled = txtName.Text.Trim().Length > 0;
            txtName.Focus();
            txtName.SelectAll();
        }

        /// <summary>10 fotoğrafı ızgara halinde, her birinin benzerlik skoru ve sonucuyla çizer.</summary>
        private void ShowAnalysisReport(EnrollmentAnalysis analysis)
        {
            var bmp = new Bitmap(640, 480);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(30, 34, 40));
                g.DrawString("Yüz Verisi Analizi", ReportTitleFont, Brushes.White, 14, 10);

                const int cell = 112, gap = 14, top = 52, left = 14;
                for (int i = 0; i < CaptureStep.Count; i++)
                {
                    int col = i % 5, row = i / 5;
                    int x = left + col * (cell + gap), y = top + row * (cell + 46);

                    CapturedPhoto photo = _session.GetPhoto(i);
                    if (photo != null)
                        using (Bitmap thumb = photo.Photo.ToBitmap())
                            g.DrawImage(thumb, x, y, cell, cell);

                    Color c = analysis.IsOutlier[i] ? Color.OrangeRed : Color.LimeGreen;
                    using (var pen = new Pen(c, 3))
                        g.DrawRectangle(pen, x, y, cell, cell);

                    string line1 = (i + 1) + ". " + CaptureStep.All[i].ShortName;
                    string line2 = analysis.IsOutlier[i]
                        ? "✗ uyumsuz %" + Math.Max(0, analysis.SimilarityToCenter[i] * 100).ToString("0")
                        : "✓ %" + (analysis.SimilarityToCenter[i] * 100).ToString("0");
                    g.DrawString(line1, ReportFont, Brushes.Gainsboro, x, y + cell + 2);
                    using (var b = new SolidBrush(c))
                        g.DrawString(line2, ReportFont, b, x, y + cell + 18);
                }

                string verdict = analysis.IsOk
                    ? "SONUÇ: Fotoğrafların hepsi aynı kişiye ait. Etiket atanabilir."
                    : "SONUÇ: " + analysis.OutlierCount + " fotoğraf uyumsuz. Bu fotoğrafları yeniden çekin.";
                string details = string.Format("Ortalama benzerlik: %{0:0}   ·   En düşük ikili benzerlik: %{1:0}",
                    analysis.AverageSimilarity * 100, Math.Max(0, analysis.MinPairSimilarity * 100));
                if (analysis.ExistingMatch != null)
                    details += "\nVeritabanında benzer kişi: " + analysis.ExistingMatch +
                               " (%" + (analysis.ExistingSimilarity * 100).ToString("0") + ")";

                using (var b = new SolidBrush(analysis.IsOk ? Color.LimeGreen : Color.OrangeRed))
                    g.DrawString(verdict, ReportTextFont, b, 14, 384);
                g.DrawString(details, ReportTextFont, Brushes.Gainsboro, 14, 410);
            }
            SetPicture(bmp);
        }

        private void MarkOutliersInList(EnrollmentAnalysis analysis)
        {
            for (int i = 0; i < lvPhotos.Items.Count; i++)
            {
                ListViewItem item = lvPhotos.Items[i];
                item.Text = (i + 1) + ". " + CaptureStep.All[i].ShortName + (analysis.IsOutlier[i] ? " ✗" : " ✓");
                item.ForeColor = analysis.IsOutlier[i] ? Color.Firebrick : Color.ForestGreen;
            }
        }

        // =====================================================================
        //  3. AŞAMA: ETİKET ATAMA
        // =====================================================================

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = _phase == Phase.Analyzed && _analysis != null && _analysis.IsOk &&
                              txtName.Text.Trim().Length > 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_analysis == null || !_analysis.IsOk)
                return;

            string name;
            try
            {
                name = FaceDatabase.ValidateLabel(txtName.Text);
            }
            catch (VisionException ex)
            {
                Warn(ex.Message);
                txtName.Focus();
                return;
            }

            if (_database.Contains(name) &&
                MessageBox.Show("'" + name + "' etiketi zaten kayıtlı. Eski fotoğrafları ve veritabanı kaydı silinip bu yüz verisiyle değiştirilsin mi?",
                    "Etiket Var", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var photos = new List<Tuple<string, float[]>>();
            for (int i = 0; i < CaptureStep.Count; i++)
            {
                CapturedPhoto p = _session.GetPhoto(i);
                if (p != null)
                    photos.Add(Tuple.Create(CaptureStep.All[i].FileName, p.Feature));
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                _database.AssignLabel(name, photos);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is VisionException)
            {
                MessageBox.Show("Kayıt tamamlanamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            _saved = true;
            SavedName = name;
            MessageBox.Show("'" + name + "' etiketi atandı ve kaydedildi.\nCanlı algılamaya dönülüyor: bu kişi kadraja girdiğinde etiketi görünecek.",
                "Kayıt Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void EnrollmentForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && ActiveControl != txtName)
            {
                CapturePhoto();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Delete && ActiveControl == lvPhotos)
            {
                DeleteSelectedPhoto();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter && ActiveControl == txtName && btnSave.Enabled)
            {
                btnSave.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void EnrollmentForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_saved && _session.CapturedCount > 0 &&
                MessageBox.Show("Çekilen " + _session.CapturedCount + " fotoğraf etiketlenmedi ve silinecek. Çıkılsın mı?",
                    "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                e.Cancel = true;
                return;
            }

            frameTimer.Stop();
            if (!_saved)
            {
                try { _store.ClearPending(); } catch (IOException) { } // Etiketlenmeyen fotoğraflar silinir
            }
            ClearLastFrame();
            _session.Dispose();
            // Kamera açık bırakılır: ana form canlı tanımaya hemen devam eder
        }

        // =====================================================================
        //  Yardımcılar
        // =====================================================================

        private void RefreshPhotoList()
        {
            _updatingList = true;
            lvPhotos.BeginUpdate();

            imgPhotos.Images.Clear();
            for (int i = 0; i < CaptureStep.Count; i++)
            {
                CapturedPhoto photo = _session.GetPhoto(i);
                imgPhotos.Images.Add(photo != null ? MakeThumbnail(photo.Photo) : MakePlaceholder(i + 1));

                ListViewItem item = lvPhotos.Items[i];
                item.ImageIndex = i;
                item.Text = (i + 1) + ". " + CaptureStep.All[i].ShortName + (photo != null ? " ✓" : "");
                item.ForeColor = SystemColors.WindowText;
            }

            lvPhotos.EndUpdate();
            _updatingList = false;

            lblCount.Text = "Çekilen fotoğraf: " + _session.CapturedCount + "/" + CaptureStep.Count;
            lblCount.ForeColor = _session.IsComplete ? Color.ForestGreen : SystemColors.ControlText;
        }

        private void UpdateStepUi()
        {
            CaptureStep step = CaptureStep.All[_session.CurrentStep];
            bool retake = _session.GetPhoto(step.Index) != null;

            lblStepTitle.Text = "Fotoğraf " + (step.Index + 1) + "/" + CaptureStep.Count + ": " + step.Instruction +
                                (retake ? "  (yeniden çekim)" : "");
            btnCapture.Text = retake ? "Yeniden Çek (Space)" : "Fotoğraf Çek (Space)";

            for (int i = 0; i < lvPhotos.Items.Count; i++)
                lvPhotos.Items[i].BackColor = i == _session.CurrentStep ? Color.LightYellow : SystemColors.Window;
        }

        private void SetPicture(Bitmap bmp)
        {
            Image old = pictureLive.Image;
            pictureLive.Image = bmp;
            if (old != null) old.Dispose();
        }

        private void SetPoseHint(string text, Color color)
        {
            lblPoseHint.Text = text;
            lblPoseHint.ForeColor = color;
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static Bitmap MakeThumbnail(Cv.Mat photo)
        {
            using (Bitmap full = photo.ToBitmap())
                return new Bitmap(full, new Size(80, 80));
        }

        private static Bitmap MakePlaceholder(int number)
        {
            var bmp = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var font = new Font("Segoe UI", 20, FontStyle.Bold))
            using (var pen = new Pen(Color.Silver, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            {
                g.Clear(Color.Gainsboro);
                g.DrawRectangle(pen, 2, 2, 75, 75);
                var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(number.ToString(), font, Brushes.Gray, new RectangleF(0, 0, 80, 80), center);
            }
            return bmp;
        }

        private DetectedFace GetMainFace()
        {
            return _lastFaces.Where(f => f.Feature != null).OrderByDescending(f => f.Area).FirstOrDefault()
                   ?? _lastFaces.OrderByDescending(f => f.Area).FirstOrDefault();
        }

        private void ClearLastFrame()
        {
            foreach (DetectedFace f in _lastFaces)
                f.Dispose();
            _lastFaces = new List<DetectedFace>();

            if (_lastFrame != null)
            {
                _lastFrame.Dispose();
                _lastFrame = null;
            }
        }
    }
}
