using System;
using System.IO;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Görüntü dosyası okuma/yazma.
    /// Cv2.ImRead / ImWrite Windows'ta Türkçe karakterli (ör. "Masaüstü") yollarda başarısız olabildiği için
    /// dosya .NET ile okunup/yazılıp bellekte kodlanır (ImDecode / ImEncode).
    /// </summary>
    public static class ImageIO
    {
        public static Mat Read(string path, ImreadModes mode)
        {
            if (!File.Exists(path))
                throw new VisionException("Dosya bulunamadı: " + path);

            byte[] bytes;
            try
            {
                bytes = File.ReadAllBytes(path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new VisionException("Dosya okunamadı: " + ex.Message, ex);
            }

            Mat mat = Cv2.ImDecode(bytes, mode);
            if (mat == null || mat.Empty())
            {
                if (mat != null) mat.Dispose();
                throw new VisionException("Dosya geçerli bir resim değil: " + Path.GetFileName(path));
            }
            return mat;
        }

        public static void WritePng(string path, Mat image)
        {
            byte[] buffer;
            if (!Cv2.ImEncode(".png", image, out buffer))
                throw new VisionException("Görüntü PNG olarak kodlanamadı.");

            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, buffer);
        }
    }
}
