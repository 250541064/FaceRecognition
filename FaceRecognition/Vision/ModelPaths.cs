using System;
using System.IO;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Model dosyalarının yerini bulur. OpenCV, Windows'ta Türkçe karakterli
    /// (ör. "Masaüstü") klasör yollarını açamayabildiği için gerekirse dosyayı
    /// C:\ProgramData altına kopyalayıp o yolu kullanır.
    /// </summary>
    public static class ModelPaths
    {
        public static string Resolve(string fileName)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Models", fileName);
            if (!File.Exists(path))
                throw new VisionException(
                    "Model dosyası bulunamadı:\n" + path +
                    "\n\nModels klasöründeki .onnx dosyalarının çıktı klasörüne kopyalandığından emin olun.");

            if (IsAscii(path))
                return path;

            string safe = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "YMH219FaceRecognition", fileName);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(safe));
                if (!File.Exists(safe) || new FileInfo(safe).Length != new FileInfo(path).Length)
                    File.Copy(path, safe, true);
                return safe;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return path; // Kopyalanamazsa orijinal yol denenir
            }
        }

        private static bool IsAscii(string s)
        {
            foreach (char c in s)
                if (c > 127) return false;
            return true;
        }
    }
}
