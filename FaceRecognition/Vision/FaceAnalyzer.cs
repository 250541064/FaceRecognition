using System;
using System.Collections.Generic;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Algılama + hizalama + vektör çıkarma + tanıma adımlarını birleştirir.
    /// </summary>
    public class FaceAnalyzer
    {
        private readonly YuNetFaceDetector _detector;
        private readonly SFaceEmbedder _embedder;
        private readonly FaceDatabase _database;

        public FaceAnalyzer(YuNetFaceDetector detector, SFaceEmbedder embedder, FaceDatabase database)
        {
            if (detector == null) throw new ArgumentNullException("detector");
            if (embedder == null) throw new ArgumentNullException("embedder");
            if (database == null) throw new ArgumentNullException("database");
            _detector = detector;
            _embedder = embedder;
            _database = database;
        }

        /// <summary>Dönen listedeki nesneler Dispose edilmelidir (hizalanmış yüz Mat'larını tutarlar).</summary>
        public List<DetectedFace> Analyze(Mat bgrFrame, bool recognize)
        {
            var result = new List<DetectedFace>();

            foreach (FaceDetection det in _detector.Detect(bgrFrame))
            {
                Mat aligned = _embedder.AlignCrop(bgrFrame, det.Landmarks);
                float[] feature = aligned != null ? _embedder.Extract(aligned) : null;

                RecognitionResult rec = (recognize && feature != null)
                    ? _database.Identify(feature)
                    : RecognitionResult.NotAvailable;

                result.Add(new DetectedFace(det, aligned, feature, rec));
            }
            return result;
        }

        /// <summary>
        /// Kayıtlı bir fotoğraftaki (en büyük) yüzün vektörünü çıkarır. Yüz bulunamazsa null.
        /// FaceDatabase.Rebuild tarafından kullanılır.
        /// </summary>
        public float[] ExtractFromPhoto(Mat bgrPhoto)
        {
            FaceDetection best = null;
            foreach (FaceDetection det in _detector.Detect(bgrPhoto))
            {
                if (best == null || det.Bounds.Width * det.Bounds.Height > best.Bounds.Width * best.Bounds.Height)
                    best = det;
            }
            if (best == null)
                return null;

            using (Mat aligned = _embedder.AlignCrop(bgrPhoto, best.Landmarks))
            {
                return aligned == null ? null : _embedder.Extract(aligned);
            }
        }
    }

    /// <summary>Karede bulunan tek bir yüz ve analiz sonuçları.</summary>
    public class DetectedFace : IDisposable
    {
        public FaceDetection Detection { get; private set; }
        public Mat AlignedFace { get; private set; }
        public float[] Feature { get; private set; }
        public RecognitionResult Recognition { get; private set; }

        public DetectedFace(FaceDetection detection, Mat alignedFace, float[] feature, RecognitionResult recognition)
        {
            Detection = detection;
            AlignedFace = alignedFace;
            Feature = feature;
            Recognition = recognition;
        }

        public Rect Bounds
        {
            get { return Detection.Bounds; }
        }

        public int Area
        {
            get { return Bounds.Width * Bounds.Height; }
        }

        /// <summary>Kayıt fotoğrafı olarak uygun mu? (yüz vektörü çıkarılabildi, yeterli güven ve boyut)
        /// Yana dönük açılarda algılama güveni düştüğü için eşik 0.8 tutuldu.</summary>
        public bool IsGoodForEnrollment
        {
            get { return Feature != null && Detection.Score >= 0.8f && Bounds.Width >= 70; }
        }

        /// <summary>5 yüz noktasından tahmin edilen baş pozu.</summary>
        public HeadPose Pose
        {
            get { return HeadPose.FromLandmarks(Detection.Landmarks); }
        }

        public void Dispose()
        {
            if (AlignedFace != null)
            {
                AlignedFace.Dispose();
                AlignedFace = null;
            }
        }
    }
}
