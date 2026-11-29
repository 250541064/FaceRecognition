using System;

namespace FaceRecognition.Vision
{
    /// <summary>Kamera / model / görüntü işlemleriyle ilgili, kullanıcıya gösterilebilecek hata.</summary>
    public class VisionException : Exception
    {
        public VisionException(string message) : base(message) { }

        public VisionException(string message, Exception inner) : base(message, inner) { }
    }
}
