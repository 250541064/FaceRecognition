using System;
using System.Linq;
using FaceRecognition.Vision;
using OpenCvSharp;

namespace FaceRecognition.Enrollment
{
    /// <summary>Kayıt sırasında çekilmiş tek bir fotoğraf.</summary>
    public class CapturedPhoto : IDisposable
    {
        /// <summary>Kaydedilecek yüz fotoğrafı (yüz + çevresi, 256x256 renkli).</summary>
        public Mat Photo { get; private set; }

        /// <summary>SFace yüz vektörü (aynı kişi kontrolü için). Bulunamadıysa null.</summary>
        public float[] Feature { get; private set; }

        public HeadPose Pose { get; private set; }

        /// <summary>YuNet algılama güveni (0-1).</summary>
        public float DetectionScore { get; private set; }

        /// <summary>Çekim anında poz, adımın talimatına uyuyor muydu?</summary>
        public bool PoseMatched { get; private set; }

        public CapturedPhoto(Mat photo, float[] feature, HeadPose pose, float detectionScore, bool poseMatched)
        {
            Photo = photo;
            Feature = feature;
            Pose = pose ?? HeadPose.Frontal;
            DetectionScore = detectionScore;
            PoseMatched = poseMatched;
        }

        public void Dispose()
        {
            if (Photo != null)
            {
                Photo.Dispose();
                Photo = null;
            }
        }
    }

    /// <summary>
    /// Bir kişinin 10 açılı kayıt işleminin durumu (arayüzden bağımsız). Fotoğraflar yalnızca canlı kameradan çekilir.
    /// Her adımın bir "yuvası" vardır; fotoğraf çekilir, silinir veya yeniden çekilir.
    /// </summary>
    public class EnrollmentSession : IDisposable
    {
        public const int PhotoSize = 256;

        private readonly CapturedPhoto[] _slots = new CapturedPhoto[CaptureStep.Count];

        /// <summary>Bir sonraki çekimin yapılacağı adım.</summary>
        public int CurrentStep { get; set; }


        public CapturedPhoto GetPhoto(int step)
        {
            return _slots[step];
        }

        public int CapturedCount
        {
            get { return _slots.Count(s => s != null); }
        }

        public bool IsComplete
        {
            get { return CapturedCount == CaptureStep.Count; }
        }

        /// <summary>Poz karşılaştırması için referans: çekildiyse 1. adımdaki (düz) poz.</summary>
        public HeadPose ReferencePose
        {
            get { return _slots[0] != null ? _slots[0].Pose : HeadPose.Frontal; }
        }

        /// <summary>Adıma fotoğraf yerleştirir (varsa eskisini değiştirir) ve sıradaki boş adıma geçer.</summary>
        public void SetPhoto(int step, CapturedPhoto photo)
        {
            if (_slots[step] != null)
                _slots[step].Dispose();
            _slots[step] = photo;
            CurrentStep = NextMissing(step);
        }

        public void RemovePhoto(int step)
        {
            if (_slots[step] == null) return;
            _slots[step].Dispose();
            _slots[step] = null;
            CurrentStep = step;
        }

        /// <summary>Verilen adımdan itibaren ilk boş adım; hepsi doluysa verilen adım.</summary>
        public int NextMissing(int from)
        {
            for (int i = 1; i <= CaptureStep.Count; i++)
            {
                int idx = (from + i) % CaptureStep.Count;
                if (_slots[idx] == null) return idx;
            }
            return from;
        }

        /// <summary>Yeni yüz, daha önce çekilenlerle aynı kişi mi? En yüksek benzerliği döndürür (karşılaştırılacak yoksa NaN).</summary>
        public double BestSimilarityToOthers(float[] feature, int exceptStep)
        {
            if (feature == null) return double.NaN;

            double best = double.NaN;
            for (int i = 0; i < _slots.Length; i++)
            {
                if (i == exceptStep || _slots[i] == null || _slots[i].Feature == null) continue;
                double s = SFaceEmbedder.CosineSimilarity(feature, _slots[i].Feature);
                if (double.IsNaN(best) || s > best) best = s;
            }
            return best;
        }

        /// <summary>
        /// Karedeki yüzün çevresini kare olarak keser (yüz genişliğinin ~1.8 katı) ve 256x256'ya ölçekler.
        /// Kaydedilen fotoğraf böylece hem GitHub'da okunaklı olur hem de yeniden yüklendiğinde yüz tekrar algılanabilir.
        /// </summary>
        public static Mat CropFacePhoto(Mat frame, Rect face)
        {
            int size = (int)(Math.Max(face.Width, face.Height) * 1.8);
            int cx = face.X + face.Width / 2;
            int cy = face.Y + face.Height / 2;

            var square = new Rect(cx - size / 2, cy - size / 2, size, size);
            Rect clipped = square.Intersect(new Rect(0, 0, frame.Width, frame.Height));

            using (var roi = new Mat(frame, clipped))
            {
                var photo = new Mat();
                Cv2.Resize(roi, photo, new Size(PhotoSize, PhotoSize));
                return photo;
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i] != null)
                {
                    _slots[i].Dispose();
                    _slots[i] = null;
                }
            }
        }
    }
}
