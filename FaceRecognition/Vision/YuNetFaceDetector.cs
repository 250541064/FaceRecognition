using System;
using System.Collections.Generic;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// YuNet derin öğrenme (CNN) yüz algılayıcısı (OpenCV FaceDetectorYN).
    /// Haar Cascade'e göre farklı açı, ışık ve küçük yüzlerde çok daha başarılıdır ve
    /// her yüz için 5 nokta (2 göz, burun, 2 ağız köşesi) verir; bu noktalar tanıma öncesi hizalamada kullanılır.
    /// </summary>
    public class YuNetFaceDetector : IDisposable
    {
        public const string ModelFile = "face_detection_yunet_2023mar.onnx";

        private readonly string _modelPath;
        private FaceDetectorYN _detector;
        private Size _inputSize;

        /// <summary>Bu güven skorunun altındaki algılamalar yok sayılır.</summary>
        public float ScoreThreshold { get; private set; }

        public YuNetFaceDetector(float scoreThreshold = 0.8f)
        {
            ScoreThreshold = scoreThreshold;
            _modelPath = ModelPaths.Resolve(ModelFile);

            try
            {
                CreateDetector(new Size(320, 320)); // Modelin açılabildiğini hemen doğrula
            }
            catch (Exception ex)
            {
                throw new VisionException("Yüz algılama modeli (YuNet) yüklenemedi:\n" + ex.Message, ex);
            }
        }

        /// <summary>Renkli (BGR) görüntüdeki tüm yüzleri bulur.</summary>
        public List<FaceDetection> Detect(Mat bgrImage)
        {
            var result = new List<FaceDetection>();
            if (bgrImage == null || bgrImage.Empty())
                return result;

            // YuNet giriş boyutu görüntü boyutuyla aynı olmalı; boyut değişirse algılayıcı yeniden oluşturulur
            if (_detector == null || bgrImage.Width != _inputSize.Width || bgrImage.Height != _inputSize.Height)
                CreateDetector(new Size(bgrImage.Width, bgrImage.Height));

            using (var faces = new Mat())
            {
                _detector.Detect(bgrImage, faces);
                if (faces.Empty())
                    return result;

                // Her satır: x, y, w, h, (sağ göz, sol göz, burun, sağ ağız, sol ağız) x/y, skor  = 15 değer
                for (int i = 0; i < faces.Rows; i++)
                {
                    float score = faces.At<float>(i, 14);
                    if (score < ScoreThreshold)
                        continue;

                    var box = new Rect(
                        (int)faces.At<float>(i, 0), (int)faces.At<float>(i, 1),
                        (int)faces.At<float>(i, 2), (int)faces.At<float>(i, 3));
                    box = box.Intersect(new Rect(0, 0, bgrImage.Width, bgrImage.Height));
                    if (box.Width <= 0 || box.Height <= 0)
                        continue;

                    var landmarks = new Point2f[5];
                    for (int k = 0; k < 5; k++)
                        landmarks[k] = new Point2f(faces.At<float>(i, 4 + k * 2), faces.At<float>(i, 5 + k * 2));

                    result.Add(new FaceDetection(box, landmarks, score));
                }
            }
            return result;
        }

        private void CreateDetector(Size size)
        {
            if (_detector != null)
                _detector.Dispose();

            _detector = FaceDetectorYN.Create(_modelPath, string.Empty, size, ScoreThreshold, 0.3f, 5000);
            _inputSize = size;
        }

        public void Dispose()
        {
            if (_detector != null)
            {
                _detector.Dispose();
                _detector = null;
            }
        }
    }

    /// <summary>Algılanan tek yüz: kutu, 5 yüz noktası ve algılama güveni.</summary>
    public class FaceDetection
    {
        public Rect Bounds { get; private set; }
        public Point2f[] Landmarks { get; private set; }
        public float Score { get; private set; }

        public FaceDetection(Rect bounds, Point2f[] landmarks, float score)
        {
            Bounds = bounds;
            Landmarks = landmarks;
            Score = score;
        }
    }
}
