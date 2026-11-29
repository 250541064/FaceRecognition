using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Kayıtlı kişilerin fotoğraflarını PROJE KLASÖRÜNDE tutar:
    ///   FaceRecognition\FaceData\&lt;kişi adı&gt;\01_duz.png ... 10_gulumseme.png
    /// Böylece fotoğraflar git ile commit'lenip GitHub'da görünür.
    /// Uygulama bin\Debug\... altından çalıştığı için .csproj dosyası bulunana kadar üst klasörlere çıkılır.
    /// </summary>
    public class FaceDataStore
    {
        private const string ProjectFile = "FaceRecognition.csproj";

        public string Root { get; private set; }

        /// <summary>Klasör proje dizininde mi (true) yoksa exe'nin yanında mı (false)?</summary>
        public bool IsInsideProject { get; private set; }

        public FaceDataStore()
        {
            string projectDir = FindProjectDirectory();
            IsInsideProject = projectDir != null;
            Root = Path.Combine(projectDir ?? AppContext.BaseDirectory, "FaceData");
            Directory.CreateDirectory(Root);
        }

        private static string FindProjectDirectory()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 8 && dir != null; i++, dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, ProjectFile)))
                    return dir.FullName;
            }
            return null;
        }

        /// <summary>Kayıtlı kişiler ve fotoğraf sayıları (ada göre sıralı).</summary>
        public List<KeyValuePair<string, int>> GetPeople()
        {
            return Directory.GetDirectories(Root)
                .Select(Path.GetFileName)
                .Where(n => !n.StartsWith("."))
                .OrderBy(n => n)
                .Select(n => new KeyValuePair<string, int>(n, GetPhotoFiles(n).Length))
                .ToList();
        }

        public bool PersonExists(string name)
        {
            return Directory.Exists(GetPersonFolder(name));
        }

        public string GetPersonFolder(string name)
        {
            return Path.Combine(Root, name);
        }

        public string[] GetPhotoFiles(string name)
        {
            string folder = GetPersonFolder(name);
            if (!Directory.Exists(folder))
                return new string[0];
            return Directory.GetFiles(folder, "*.png").OrderBy(f => f).ToArray();
        }

        // ---------- Etiketlenmemiş yeni kayıt (çekim sırasında fotoğrafların tutulduğu yer) ----------

        /// <summary>Çekilen fotoğrafların etiket atanana kadar bekletildiği klasör (.gitignore ile hariç).</summary>
        public string PendingFolder
        {
            get { return Path.Combine(Root, ".yeni_kayit"); }
        }

        /// <summary>Çekilen fotoğrafı hemen bekleme klasörüne kaydeder (aynı adım yeniden çekilirse üzerine yazar).</summary>
        public void SavePendingPhoto(string fileName, Mat photo)
        {
            ImageIO.WritePng(Path.Combine(PendingFolder, fileName), photo);
        }

        public void DeletePendingPhoto(string fileName)
        {
            string file = Path.Combine(PendingFolder, fileName);
            if (File.Exists(file))
                File.Delete(file);
        }

        public void ClearPending()
        {
            if (Directory.Exists(PendingFolder))
                Directory.Delete(PendingFolder, true);
        }

        /// <summary>
        /// Bekleyen fotoğrafları etiket adlı klasöre taşır. Aynı adlı eski kayıt varsa silinir.
        /// </summary>
        public void CommitPending(string name)
        {
            name = FaceDatabase.ValidateLabel(name);
            if (!Directory.Exists(PendingFolder) || Directory.GetFiles(PendingFolder, "*.png").Length == 0)
                throw new IOException("Kaydedilecek fotoğraf bulunamadı: " + PendingFolder);

            string target = GetPersonFolder(name);
            if (Directory.Exists(target))
                Directory.Delete(target, true);
            Directory.Move(PendingFolder, target);
        }

        /// <summary>Kişi klasörünü tüm fotoğraflarıyla siler.</summary>
        public void DeletePerson(string name)
        {
            string folder = GetPersonFolder(name);
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
        }
    }
}
