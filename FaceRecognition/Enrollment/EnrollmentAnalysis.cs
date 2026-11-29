using System;
using System.Collections.Generic;
using System.Linq;
using FaceRecognition.Vision;

namespace FaceRecognition.Enrollment
{
    /// <summary>
    /// Çekilen 10 fotoğrafın analizi:
    ///  • Her fotoğrafın yüz vektörü ortalama yüz vektörüne (merkez) ne kadar benziyor?
    ///  • Fotoğraflar arasında en düşük benzerlik ne? (hepsi aynı kişi mi?)
    ///  • Bu yüz veritabanında zaten kayıtlı bir kişiye mi ait?
    /// </summary>
    public class EnrollmentAnalysis
    {
        /// <summary>Merkeze benzerliği bunun altında kalan fotoğraf "uyumsuz" sayılır.</summary>
        public const double OutlierThreshold = 0.40;

        public double[] SimilarityToCenter { get; private set; }
        public bool[] IsOutlier { get; private set; }
        public double AverageSimilarity { get; private set; }
        public double MinPairSimilarity { get; private set; }
        public int MissingFeatureCount { get; private set; }

        /// <summary>Tüm fotoğrafların ortalama (normalize) yüz vektörü.</summary>
        public float[] Center { get; private set; }

        /// <summary>Veritabanında bu yüze benzeyen kayıtlı kişi (yoksa null).</summary>
        public string ExistingMatch { get; private set; }
        public double ExistingSimilarity { get; private set; }

        public bool IsOk
        {
            get { return MissingFeatureCount == 0 && !IsOutlier.Any(o => o); }
        }

        public int OutlierCount
        {
            get { return IsOutlier.Count(o => o); }
        }

        public static EnrollmentAnalysis Run(EnrollmentSession session, FaceDatabase database)
        {
            int n = CaptureStep.Count;
            var a = new EnrollmentAnalysis
            {
                SimilarityToCenter = new double[n],
                IsOutlier = new bool[n]
            };

            var features = new List<float[]>();
            for (int i = 0; i < n; i++)
            {
                CapturedPhoto p = session.GetPhoto(i);
                if (p == null || p.Feature == null) a.MissingFeatureCount++;
                else features.Add(p.Feature);
            }
            if (features.Count == 0)
            {
                a.Center = null;
                for (int i = 0; i < n; i++) a.IsOutlier[i] = true;
                return a;
            }

            // Merkez vektör: ortalama alınıp yeniden normalize edilir
            var center = new float[features[0].Length];
            foreach (float[] f in features)
                for (int k = 0; k < center.Length; k++)
                    center[k] += f[k];
            double norm = Math.Sqrt(center.Sum(v => (double)v * v));
            for (int k = 0; k < center.Length; k++)
                center[k] = (float)(center[k] / norm);
            a.Center = center;

            for (int i = 0; i < n; i++)
            {
                CapturedPhoto p = session.GetPhoto(i);
                if (p == null || p.Feature == null)
                {
                    a.IsOutlier[i] = true;
                    continue;
                }
                a.SimilarityToCenter[i] = SFaceEmbedder.CosineSimilarity(p.Feature, center);
                a.IsOutlier[i] = a.SimilarityToCenter[i] < OutlierThreshold;
            }

            a.AverageSimilarity = a.SimilarityToCenter.Where((s, i) => session.GetPhoto(i) != null && session.GetPhoto(i).Feature != null).DefaultIfEmpty(0).Average();

            double minPair = 1;
            for (int i = 0; i < features.Count; i++)
                for (int j = i + 1; j < features.Count; j++)
                    minPair = Math.Min(minPair, SFaceEmbedder.CosineSimilarity(features[i], features[j]));
            a.MinPairSimilarity = minPair;

            // Veritabanında zaten var mı?
            RecognitionResult match = database.Identify(center);
            if (match.HasResult && match.IsKnown)
            {
                a.ExistingMatch = match.Label;
                a.ExistingSimilarity = match.Similarity;
            }
            return a;
        }
    }
}
