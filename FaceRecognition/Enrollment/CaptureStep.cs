using System;
using System.Collections.Generic;
using FaceRecognition.Vision;

namespace FaceRecognition.Enrollment
{
    /// <summary>
    /// Kayıt sırasında istenen tek bir çekim açısı (ör. "hafif sağa dönük").
    /// Poz kontrolü yalnızca yol göstericidir; kullanıcı poz tutmasa da çekebilir.
    /// </summary>
    public class CaptureStep
    {
        public int Index { get; private set; }

        /// <summary>Dosya adında kullanılan kısa ad (ör. "03_sag_fazla.png").</summary>
        public string FileKey { get; private set; }

        public string ShortName { get; private set; }
        public string Instruction { get; private set; }

        private readonly Func<HeadPose, bool> _check;

        private CaptureStep(int index, string fileKey, string shortName, string instruction, Func<HeadPose, bool> check)
        {
            Index = index;
            FileKey = fileKey;
            ShortName = shortName;
            Instruction = instruction;
            _check = check;
        }

        public string FileName
        {
            get { return (Index + 1).ToString("00") + "_" + FileKey + ".png"; }
        }

        /// <summary>Referans (düz bakış) poza göre fark verilerek pozun uygun olup olmadığı kontrol edilir.</summary>
        public bool Matches(HeadPose relativePose)
        {
            return _check(relativePose);
        }

        /// <summary>10 adımlık çekim planı.</summary>
        public static readonly IReadOnlyList<CaptureStep> All = new List<CaptureStep>
        {
            new CaptureStep(0, "duz",       "Düz",          "Kameraya DÜZ bakın",
                p => Math.Abs(p.Yaw) < 0.12 && Math.Abs(p.Roll) < 8),
            new CaptureStep(1, "sag_hafif", "Sağa (hafif)", "Başınızı hafifçe SAĞA çevirin",
                p => p.Yaw <= -0.10 && p.Yaw >= -0.35),
            new CaptureStep(2, "sag_fazla", "Sağa (fazla)", "Başınızı daha fazla SAĞA çevirin",
                p => p.Yaw <= -0.30),
            new CaptureStep(3, "sol_hafif", "Sola (hafif)", "Başınızı hafifçe SOLA çevirin",
                p => p.Yaw >= 0.10 && p.Yaw <= 0.35),
            new CaptureStep(4, "sol_fazla", "Sola (fazla)", "Başınızı daha fazla SOLA çevirin",
                p => p.Yaw >= 0.30),
            new CaptureStep(5, "yukari",    "Yukarı",       "Çenenizi hafifçe YUKARI kaldırın",
                p => p.Pitch <= -0.05),
            new CaptureStep(6, "asagi",     "Aşağı",        "Başınızı hafifçe AŞAĞI eğin",
                p => p.Pitch >= 0.05),
            new CaptureStep(7, "sag_yatik", "Sağa yatık",   "Başınızı SAĞ omzunuza doğru yatırın",
                p => p.Roll <= -10),
            new CaptureStep(8, "sol_yatik", "Sola yatık",   "Başınızı SOL omzunuza doğru yatırın",
                p => p.Roll >= 10),
            new CaptureStep(9, "gulumseme", "Gülümseme",    "Kameraya düz bakıp GÜLÜMSEYİN",
                p => Math.Abs(p.Yaw) < 0.15 && Math.Abs(p.Roll) < 10)
        };

        public static int Count
        {
            get { return All.Count; }
        }
    }
}
