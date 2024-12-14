using Android.Content;
using Android.Views;
using Android.Graphics;
using FoolCam.Platforms.Android.Views;
using Microsoft.Maui.Handlers;
using Android.Hardware.Camera2;
using Android.Media;
using Android.Widget;

namespace FoolCam.Platforms.Android.Handlers
{
    public class AndroidCameraViewHandler : ViewHandler<AndroidCameraView, global::Android.Views.View> , ICameraControl
    {
        private CameraManager _cameraManager;
        public CameraDevice _cameraDevice;
        private CameraCaptureSession _captureSession;
        private SurfaceView _surfaceView;
        private MediaRecorder mediaRecorder;
        private string outputPath;
        private bool isRecording = false;

        public AndroidCameraViewHandler() : base(new PropertyMapper<AndroidCameraView>())
        {
        }

        protected override global::Android.Views.View CreatePlatformView()
        {
            _surfaceView = new SurfaceView(Context);
            // Füge den SurfaceHolderCallback hinzu

            _surfaceView.Holder.AddCallback(new SurfaceHolderCallback(this));

            return _surfaceView;
        }

        protected override void ConnectHandler(global::Android.Views.View platformView)
        {
            base.ConnectHandler(platformView);
        }

        public void InitializeCamera()
        {
            try
            {
                _cameraManager = (CameraManager)Context.GetSystemService(Context.CameraService);
                var cameraId = _cameraManager.GetCameraIdList()[0]; // Nimm die erste Kamera

                _cameraManager.OpenCamera(cameraId, new CameraStateCallback(_surfaceView,this), null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler beim Initialisieren der Kamera: {ex.Message}");
            }
        }

        private class CameraStateCallback : CameraDevice.StateCallback
        {
            private readonly SurfaceView _surfaceView;
            private readonly AndroidCameraViewHandler _handler;

            public CameraStateCallback(SurfaceView surfaceView, AndroidCameraViewHandler handler)
            {
                _surfaceView = surfaceView;
                _handler = handler;
            }

            public override void OnOpened(CameraDevice camera)
            {
                _handler._cameraDevice = camera;
                StartPreview(camera);
            }

            public override void OnDisconnected(CameraDevice camera)
            {
                camera.Close();
                _handler._cameraDevice = null;
            }

            public override void OnError(CameraDevice camera, CameraError error)
            {
                camera.Close();
                _handler._cameraDevice = null;
            }

            private void StartPreview(CameraDevice camera)
            {
                try
                {
                    var surfaceHolder = _surfaceView.Holder;
                    var surface = surfaceHolder.Surface;

                    // Erstelle einen Surface für den MediaRecorder
                    var mediaRecorderSurface = _handler.mediaRecorder.Surface;

                    // Erstelle einen CaptureRequest für die Vorschau
                    var previewRequestBuilder = camera.CreateCaptureRequest(CameraTemplate.Preview);
                    previewRequestBuilder.AddTarget(surface); // Füge den Surface für die Vorschau hinzu
                    previewRequestBuilder.AddTarget(mediaRecorderSurface); // Füge den Surface für den MediaRecorder hinzu

                    // Erstelle die CaptureSession mit beiden Surfaces
                    camera.CreateCaptureSession(new List<Surface> { surface, mediaRecorderSurface }, new CameraCaptureSessionStateCallback(previewRequestBuilder), null);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Fehler beim Starten der Vorschau: {ex.Message}");
                }
            }
        }

        private class SurfaceHolderCallback : Java.Lang.Object, ISurfaceHolderCallback
        {
            private readonly AndroidCameraViewHandler _handler;

            public SurfaceHolderCallback(AndroidCameraViewHandler handler)
            {
                _handler = handler;
            }

            public void SurfaceCreated(ISurfaceHolder holder)
            {
                _handler.InitializeMediaRecorder(); // Füge diese Methode hinzu
                _handler.InitializeCamera(); // Kamera hier initialisieren
            }

            public void SurfaceChanged(ISurfaceHolder holder, Format format, int width, int height) { }

            public void SurfaceDestroyed(ISurfaceHolder holder)
            {
                // Hier rufst du DisconnectHandler auf, um die Kamera zu schließen
                _handler.DisconnectHandler(_handler.PlatformView);
            }
        }

        private class CameraCaptureSessionStateCallback : CameraCaptureSession.StateCallback
        {
            private readonly CaptureRequest.Builder _previewRequestBuilder;

            public CameraCaptureSessionStateCallback(CaptureRequest.Builder previewRequestBuilder)
            {
                _previewRequestBuilder = previewRequestBuilder;
            }

            public override void OnConfigured(CameraCaptureSession session)
            {
                // Starte die Vorschau
                session.SetRepeatingRequest(_previewRequestBuilder.Build(), null, null);
            }

            public override void OnConfigureFailed(CameraCaptureSession session)
            {
                // Fehlerbehandlung
                Console.WriteLine("Fehler beim Konfigurieren der CaptureSession.");
            }
        }
        public void InitializeMediaRecorder()
        {
            mediaRecorder = new MediaRecorder();
            mediaRecorder.SetAudioSource(AudioSource.Mic);
            mediaRecorder.SetVideoSource(VideoSource.Surface);
            mediaRecorder.SetOutputFormat(OutputFormat.Mpeg4);
            mediaRecorder.SetAudioEncoder(AudioEncoder.Aac);
            mediaRecorder.SetVideoEncoder(VideoEncoder.H264);
            mediaRecorder.SetVideoSize(1920, 1080);
            mediaRecorder.SetVideoFrameRate(30);
            mediaRecorder.SetVideoEncodingBitRate(10000000);
            outputPath = System.IO.Path.Combine(global::Android.App.Application.Context.GetExternalFilesDir(global::Android.OS.Environment.DirectoryMovies).AbsolutePath, "Recording_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + "_" + DateTime.Now.Hour + "_" + DateTime.Now.Minute + "_" + DateTime.Now.Second + "_" + DateTime.Now.Millisecond + ".mp4");
            mediaRecorder.SetOutputFile(outputPath); // Setze den OutputFile hier

            try
            {
                mediaRecorder.Prepare(); // Bereite den MediaRecorder vor
            }
            catch (Exception ex)
            {
                mediaRecorder?.Release();
                mediaRecorder = null;
                throw new InvalidOperationException("Fehler beim Vorbereiten des MediaRecorders: " + ex.Message);
            }
        }


        public void StartRecording(string outputPath)
        {
            if (_cameraDevice == null) return;

            try
            {
                mediaRecorder.Start(); // Starte die Aufnahme
                isRecording = true;
            }
            catch (Exception ex)
            {
                mediaRecorder?.Release();
                mediaRecorder = null;
                throw new InvalidOperationException("Fehler beim Starten der Aufnahme: " + ex.Message);
            }
        }



        public void StopRecording()
        {
            if (mediaRecorder == null || !isRecording) return;

            try
            {
                mediaRecorder.Stop();
                Toast.MakeText(this.Context, "Gespeichert: " + outputPath, ToastLength.Long).Show();
            }
            catch (Java.Lang.IllegalStateException ex)
            {
                throw new InvalidOperationException("Fehler beim Stoppen der Aufnahme: " + ex.Message);
            }
            finally
            {
                //mediaRecorder.Release();
                mediaRecorder = null;
                isRecording = false; // Setze den Status zurück
            }
        }


        protected override void DisconnectHandler(global::Android.Views.View platformView)
        {
            base.DisconnectHandler(platformView);
            _captureSession?.Close();
            _cameraDevice?.Close();
        }
    }
}
