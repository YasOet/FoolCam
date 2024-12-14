using Android.Content;
using Android.Hardware.Camera2;
using Android.Media;
using FoolCam.Interfaces;
using System.IO;

namespace FoolCam.Platforms.Android.Views
{
    public class AndroidCameraView : Microsoft.Maui.Controls.View, ICameraView
    {
        private Context context;
        private CameraDevice cameraDevice;
        private CameraCaptureSession captureSession;
        private MediaRecorder mediaRecorder;
        private string filePath;

        LayoutOptions VerticalOptions { get; set; }
        LayoutOptions HorizontalOptions { get; set; }

        public void StartRecording()
        {
            filePath = Path.Combine(global::Android.App.Application.Context.GetExternalFilesDir(global::Android.OS.Environment.DirectoryMovies).AbsolutePath, "Recording_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + "_" + DateTime.Now.Hour + "_" + DateTime.Now.Minute + "_" + DateTime.Now.Second + "_" + DateTime.Now.Millisecond + ".mp4");

            if (Handler is ICameraControl cameraControl)
            {
                cameraControl.StartRecording(filePath);
            }
        }

        public void StopRecording()
        {
            if (Handler is ICameraControl cameraControl)
            {
                cameraControl.StopRecording();
            }
        }
    }
}
