using System;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// YuNet'in 5 yüz noktasından kaba baş pozu tahmini.
    /// (Kamera görüntüsü aynalanmamış koordinatlarda hesaplanır.)
    ///  Yaw   : burnun iki göz ortasına göre yatay kayması / göz arası mesafe.  Kişi SAĞINA dönünce negatif.
    ///  Roll  : iki göz arasındaki çizginin açısı (derece).                    Kişi başını SAĞ omzuna yatırınca negatif.
    ///  Pitch : (burun - göz ortası) / (ağız ortası - göz ortası) dikey oranı. Baş yukarı kalkınca küçülür.
    /// </summary>
    public class HeadPose
    {
        public static readonly HeadPose Frontal = new HeadPose(0, 0, 0.55);

        public double Yaw { get; private set; }
        public double Roll { get; private set; }
        public double Pitch { get; private set; }

        public HeadPose(double yaw, double roll, double pitch)
        {
            Yaw = yaw;
            Roll = roll;
            Pitch = pitch;
        }

        /// <summary>Landmark sırası: sağ göz, sol göz, burun, sağ ağız köşesi, sol ağız köşesi.</summary>
        public static HeadPose FromLandmarks(Point2f[] lm)
        {
            if (lm == null || lm.Length < 5)
                return Frontal;

            Point2f rightEye = lm[0], leftEye = lm[1], nose = lm[2], rightMouth = lm[3], leftMouth = lm[4];

            double eyeMidX = (rightEye.X + leftEye.X) / 2.0;
            double eyeMidY = (rightEye.Y + leftEye.Y) / 2.0;
            double mouthMidY = (rightMouth.Y + leftMouth.Y) / 2.0;
            double eyeDist = Math.Sqrt(Math.Pow(leftEye.X - rightEye.X, 2) + Math.Pow(leftEye.Y - rightEye.Y, 2));
            if (eyeDist < 1) eyeDist = 1;

            double yaw = (nose.X - eyeMidX) / eyeDist;
            double roll = Math.Atan2(leftEye.Y - rightEye.Y, leftEye.X - rightEye.X) * 180.0 / Math.PI;
            double denom = mouthMidY - eyeMidY;
            double pitch = Math.Abs(denom) < 1 ? 0.55 : (nose.Y - eyeMidY) / denom;

            return new HeadPose(yaw, roll, pitch);
        }

        /// <summary>Bu pozun referans (düz bakış) poza göre farkı.</summary>
        public HeadPose RelativeTo(HeadPose reference)
        {
            return new HeadPose(Yaw - reference.Yaw, Roll - reference.Roll, Pitch - reference.Pitch);
        }

        public string Describe()
        {
            string turn = Yaw <= -0.10 ? "sağa dönük" : Yaw >= 0.10 ? "sola dönük" : "karşıya";
            string tilt = Roll <= -8 ? ", sağa yatık" : Roll >= 8 ? ", sola yatık" : "";
            string nod = Pitch <= -0.05 ? ", yukarı" : Pitch >= 0.05 ? ", aşağı" : "";
            return turn + tilt + nod;
        }
    }
}
