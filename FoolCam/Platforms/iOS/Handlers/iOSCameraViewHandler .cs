using UIKit;
using Microsoft.Maui.Handlers;
using FoolCam.Platforms.iOS.Views;
using AVFoundation;
using Foundation;

namespace FoolCam.Platforms.iOS.Handlers
{
    public class iOSCameraViewHandler : ViewHandler<iOSCameraView, UIView>
    {
        private AVCaptureSession _captureSession;

        public iOSCameraViewHandler(IPropertyMapper mapper) : base(mapper)
        {
        }

        protected override UIView CreatePlatformView()
        {
            return new UIView(); // Erstelle hier die UIView für die Kamera
        }

        protected override void ConnectHandler(UIView platformView)
        {
            base.ConnectHandler(platformView);
            InitializeCamera(platformView);
        }

        private void InitializeCamera(UIView platformView)
        {
            _captureSession = new AVCaptureSession();
            var videoDevice = AVCaptureDevice.GetDefaultDevice(AVMediaTypes.Video);
            var videoInput = AVCaptureDeviceInput.FromDevice(videoDevice, out NSError error);

            if (error == null && _captureSession.CanAddInput(videoInput))
            {
                _captureSession.AddInput(videoInput);
                var previewLayer = new AVCaptureVideoPreviewLayer(_captureSession)
                {
                    Frame = platformView.Bounds,
                    VideoGravity = AVLayerVideoGravity.ResizeAspectFill
                };
                platformView.Layer.AddSublayer(previewLayer);
                _captureSession.StartRunning();
            }
        }

        protected override void DisconnectHandler(UIView platformView)
        {
            base.DisconnectHandler(platformView);
            // Hier kannst du die Logik hinzufügen, um die Kamera zu schließen
            _captureSession?.StopRunning();
            _captureSession?.Dispose();
            _captureSession = null;
        }
    }
}
