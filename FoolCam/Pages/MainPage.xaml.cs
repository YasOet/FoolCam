namespace FoolCam.Pages;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Media;

public partial class MainPage : ContentPage
{
    int count = 0;
    private PageHandle ph = new PageHandle();
    private VideoBuffer vb;


    public MainPage()
    {
        InitializeComponent();
        vb = new VideoBuffer();

    }
    public void OnSettingsClicked(object sender, EventArgs args)
    {
        ph.Navgiate(new Settings(ph));
    }

    public void OnCameraLoaded(object sender, EventArgs args)
    {
        cameraView.Camera = cameraView.Cameras[1];

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            var result = await cameraView.StartCameraAsync();
        });
    }

    private async void OnRecordingClick()
    {
        if(!MediaPicker.IsCaptureSupported) return;
        try
        {
            var options = new MediaPickerOptions { Title = "Video auswählen" };
            var mediaFile = await MediaPicker.PickVideoAsync(options);

            if(mediaFile != null)
            {
                byte[] videoData = await ConvertMediaFileToByteArray(mediaFile);
                vb.AddData(videoData);
            }

        }
        catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    private async Task<byte[]> ConvertMediaFileToByteArray(FileResult mediaFile)
    {
        using (var memoryStream = new MemoryStream())
        {
            using (var stream = await mediaFile.OpenReadAsync())
            {
                await stream.CopyToAsync(memoryStream);
            }

            return memoryStream.ToArray();
        }
    }

    private async void OnSaveClick()
    {
        try
        {
            await this.SaveVideoToFile(vb.GetBufferedData());
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    private async Task OnDirectoryClickAsync()
    {
        try
        {
            var directoryPath = FileSystem.AppDataDirectory;
            await Launcher.OpenAsync(new OpenFileRequest
            {
                File = new ReadOnlyFile(directoryPath)
            });
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    private async Task SaveVideoToFile(byte[] videoData)
    {
        var fileName = "FoolCam_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + "_" + DateTime.Now.Hour + "_" + DateTime.Now.Minute + "_" + DateTime.Now.Second + "_" + DateTime.Now.Millisecond + ".mp4";
        var filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);

        using (var fileStream = File.Create(filePath))
        {
            await fileStream.WriteAsync(videoData, 0, videoData.Length);
        }
    }
}
