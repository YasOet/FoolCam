using AVFoundation;
using FoolCam.Interfaces;

namespace FoolCam.Platforms.iOS.Views;

public class iOSCameraView : View , ICameraView
{
    LayoutOptions VerticalOptions { get; set; }
    LayoutOptions HorizontalOptions { get; set; }
    public iOSCameraView()
    {

    }
    public async Task CreateCaptureSessionAsync()
    {
        var captureSession = new AVCaptureSession();
        var videoDevice = AVCaptureDevice.GetDefaultDevice(AVMediaTypes.Video);
        var videoInput = AVCaptureDeviceInput.FromDevice(videoDevice);

        if (captureSession.CanAddInput(videoInput))
        {
            captureSession.AddInput(videoInput);
        }

        var photoOutput = new AVCapturePhotoOutput();
        if (captureSession.CanAddOutput(photoOutput))
        {
            captureSession.AddOutput(photoOutput);
        }

        // Starte die Sitzung und mache ein Foto
        captureSession.StartRunning();
    }
    public void StartRecording() { }
    public void StopRecording() { }
}