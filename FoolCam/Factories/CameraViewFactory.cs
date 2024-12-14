// CameraViewFactory.cs im Hauptprojekt
using FoolCam.Interfaces;
#if ANDROID
using FoolCam.Platforms.Android.Views; // Namespace für die Android-Implementierung
using Android.Content;
#elif IOS
using FoolCam.Platforms.iOS.Views; // Namespace für die iOS-Implementierung
#endif


namespace FoolCam.Factories;
public static class CameraViewFactory
{
    public static ICameraView CreateCameraView()
    {
#if ANDROID
        return new AndroidCameraView();
#elif IOS
        return new iOSCameraView();
#else
        throw new NotSupportedException("Platform not supported");
#endif
    }
}