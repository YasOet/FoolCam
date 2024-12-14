using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using Android;
using FoolCam.Platforms.Android.Handlers;
using Android.Widget;
using System.IO;

namespace FoolCam
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        const int RequestPermissionsId = 0;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            RequestPermissionsAsync();
        }

        private async void RequestPermissionsAsync()
        {
            var permissionsNeeded = new string[]
            {
                Manifest.Permission.Camera,
                Manifest.Permission.RecordAudio
            };

            // Scoped Storage: WRITE_EXTERNAL_STORAGE und READ_EXTERNAL_STORAGE sind nicht mehr erforderlich, wenn Sie getExternalFilesDir() verwenden
            // var permissionsNeeded = new string[]
            // {
            //     Manifest.Permission.WriteExternalStorage,
            //     Manifest.Permission.ReadExternalStorage,
            //     Manifest.Permission.Camera,
            //     Manifest.Permission.RecordAudio
            // };

            var permissionsGranted = true;

            foreach (var permission in permissionsNeeded)
            {
                if (ContextCompat.CheckSelfPermission(this, permission) != (int)Permission.Granted)
                {
                    permissionsGranted = false;
                    break;
                }
            }

            if (!permissionsGranted)
            {
                // Berechtigungen anfordern
                ActivityCompat.RequestPermissions(this, permissionsNeeded, RequestPermissionsId);
            }
            else
            {
                // Berechtigungen wurden bereits erteilt, initialisiere den Handler hier
                InitializeCameraHandler();
            }
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            if (requestCode == RequestPermissionsId)
            {
                bool allPermissionsGranted = true;

                for (int i = 0; i < grantResults.Length; i++)
                {
                    if (grantResults[i] != Permission.Granted)
                    {
                        allPermissionsGranted = false;
                        break;
                    }
                }

                if (allPermissionsGranted)
                {
                    // Berechtigungen wurden erteilt, initialisiere den Handler
                    InitializeCameraHandler();
                }
                else
                {
                    // Berechtigungen wurden nicht erteilt, zeige eine Nachricht an
                    Toast.MakeText(this, "Berechtigungen sind erforderlich, um die App zu verwenden.", ToastLength.Long).Show();
                    // Optional: Beenden Sie die App oder navigieren Sie zu einem anderen Bildschirm
                    Finish(); // oder Process.KillProcess(Process.MyPid());
                }
            }
        }

        private void InitializeCameraHandler()
        {
            // Hier kannst du den AndroidCameraViewHandler initialisieren
            var cameraViewHandler = new AndroidCameraViewHandler();
            // Füge hier weitere Logik hinzu, um den Handler zu verwenden

            // Beispiel für den Zugriff auf den externen Speicher
            string filePath = Path.Combine(Android.App.Application.Context.GetExternalFilesDir(Android.OS.Environment.DirectoryMovies).AbsolutePath, "output.mp4");
            // Hier können Sie mit filePath arbeiten, z.B. eine Datei erstellen oder darauf zugreifen
        }
    }
}
