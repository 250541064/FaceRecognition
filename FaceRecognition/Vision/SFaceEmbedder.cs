using System;
using System.IO;
using OpenCvSharp;
using OpenCvSharp.Dnn;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// SFace derin öğrenme modeli ile yüzü 128 boyutlu bir vektöre (embedding) dönüştürür.
    /// Aynı kişinin vektörleri birbirine yakın, farklı kişilerinki uzak olur; karşılaştırma kosinüs benzerliğiyle yapılır.
    ///
    /// Adımlar (OpenCV FaceRecognizerSF ile aynı):
    ///  1) 5 yüz noktası standart konumlara hizalanır (benzerlik dönüşümü) → 112x112 yüz
    ///  2) blob: ölçek 1, ortalama 0, BGR→RGB
    ///  3) ağ çıktısı L2 normalize edilir
    /// </summary>
    public class SFaceEmbedder : IDisposable
    {
        public const string ModelFile = "face_recognition_sface_2021dec.onnx";
        public const int FaceSize = 112;
        public const int FeatureLength = 128;

        /// <summary>SFace'in eğitimde kullandığı 112x112 görüntüdeki standart nokta konumları.</summary>
        private static readonly Point2f[] Template =
        {
            new Point2f(38.2946f, 51.6963f),  // sağ göz
            new Point2f(73.5318f, 51.5014f),  // sol göz
            new Point2f(56.0252f, 71.7366f),  // burun ucu
            new Point2f(41.5493f, 92.3655f),  // sağ ağız köşesi
            new Point2f(70.7299f, 92.2041f)   // sol ağız köşesi
        };

        private Net _net;

        public SFaceEmbedder()
        {
            string path = ModelPaths.Resolve(ModelFile);
            try
            {
                // Model bellekten okunur: dosya yolundaki Türkçe karakterler sorun çıkarmaz
                byte[] bytes = File.ReadAllBytes(path);
                _net = CvDnn.ReadNetFromOnnx(bytes);
            }
            catch (Exception ex)
            {
                throw new VisionException("Yüz tanıma modeli (SFace) yüklenemedi:\n" + ex.Message, ex);
            }

            if (_net == null || _net.Empty())
                throw new VisionException("Yüz tanıma modeli (SFace) boş veya bozuk: " + path);
        }

        /// <summary>Yüzü 5 noktaya göre hizalayıp 112x112 renkli görüntü olarak keser. Başarısızsa null.</summary>
        public Mat AlignCrop(Mat bgrImage, Point2f[] landmarks)
        {
            using (InputArray src = InputArray.Create(landmarks))
            using (InputArray dst = InputArray.Create(Template))
            using (Mat transform = Cv2.EstimateAffinePartial2D(src, dst, null, RobustEstimationAlgorithms.LMEDS))
            {
                if (transform == null || transform.Empty())
                    return null;

                var aligned = new Mat();
                Cv2.WarpAffine(bgrImage, aligned, transform, new Size(FaceSize, FaceSize));
                return aligned;
            }
        }

        /// <summary>Hizalanmış 112x112 yüzden L2 normalize edilmiş 128 boyutlu vektör çıkarır.</summary>
        public float[] Extract(Mat alignedFace)
        {
            using (Mat blob = CvDnn.BlobFromImage(alignedFace, 1.0, new Size(FaceSize, FaceSize),
                       new Scalar(0, 0, 0), true, false))
            {
                _net.SetInput(blob);
                using (Mat output = _net.Forward())
                using (Mat flat = output.Reshape(1, 1))
                {
                    var feature = new float[flat.Cols];
                    double norm = 0;
                    for (int i = 0; i < feature.Length; i++)
                    {
                        feature[i] = flat.At<float>(0, i);
                        norm += feature[i] * feature[i];
                    }

                    norm = Math.Sqrt(norm);
                    if (norm > 0)
                        for (int i = 0; i < feature.Length; i++)
                            feature[i] = (float)(feature[i] / norm);

                    return feature;
                }
            }
        }

        /// <summary>İki normalize vektörün kosinüs benzerliği (-1..1, büyük = daha benzer).</summary>
        public static double CosineSimilarity(float[] a, float[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return 0;

            double dot = 0;
            for (int i = 0; i < a.Length; i++)
                dot += a[i] * b[i];
            return dot;
        }

        public void Dispose()
        {
            if (_net != null)
            {
                _net.Dispose();
                _net = null;
            }
        }
    }
}
