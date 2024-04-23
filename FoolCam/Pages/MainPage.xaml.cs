namespace FoolCam.Pages;

public partial class MainPage : ContentPage
{
    int count = 0;
    private PageHandle ph = new PageHandle();


    public MainPage()
    {
        InitializeComponent();
        //cameraView.WidthRequest = Microsoft.Maui.Devices.DeviceDisplay.MainDisplayInfo.Width;
        //cameraView.HeightRequest = Microsoft.Maui.Devices.DeviceDisplay.MainDisplayInfo.Height;

    }
    private void OnSettingsClicked(object sender, EventArgs args)
    {
        ph.Navgiate(new Settings(ph));
    }

    private void OnCameraLoaded(object sender, EventArgs args)
    {
        cameraView.Camera = cameraView.Cameras[1];

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await cameraView.StopCameraAsync();
            var result = await cameraView.StartCameraAsync();
        });
    }
}
