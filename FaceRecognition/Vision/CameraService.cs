using System;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Web kamerasını açar, kare okur ve kapatır (OpenCvSharp.VideoCapture sarmalayıcısı).
    /// </summary>
    public class CameraService : IDisposable
    {
        private VideoCapture _capture;

        public bool IsRunning
        {
            get { return _capture != null && _capture.IsOpened(); }
        }

        public void Start(int cameraIndex)
        {
            Stop();

            // Windows'ta DirectShow genellikle daha hızlı açılır
            _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);
            if (!_capture.IsOpened())
            {
                _capture.Dispose();
                _capture = null;
                throw new VisionException(
                    "Kamera açılamadı (index " + cameraIndex + ").\n" +
                    "Kameranın bağlı olduğundan, başka bir uygulama tarafından kullanılmadığından ve " +
                    "Windows gizlilik ayarlarında kamera erişimine izin verildiğinden emin olun.");
            }

            _capture.Set(VideoCaptureProperties.FrameWidth, 640);
            _capture.Set(VideoCaptureProperties.FrameHeight, 480);
        }

        /// <summary>Bir kare okur. Okunamazsa null döner. Dönen Mat çağıran tarafından Dispose edilmelidir.</summary>
        public Mat ReadFrame()
        {
            if (!IsRunning)
                return null;

            var frame = new Mat();
            if (!_capture.Read(frame) || frame.Empty())
            {
                frame.Dispose();
                return null;
            }
            return frame;
        }

        public void Stop()
        {
            if (_capture == null) return;
            _capture.Release();
            _capture.Dispose();
            _capture = null;
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
