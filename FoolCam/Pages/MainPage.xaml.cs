using Microsoft.Maui.Controls.PlatformConfiguration;

namespace FoolCam.Pages;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Media;
using Microsoft.Maui;
using System.Diagnostics;
using System.Reflection.PortableExecutable;

public partial class MainPage : ContentPage
{
    int count = 0;
    private PageHandle ph = new PageHandle();
    private VideoBuffer vb;
    private SettingsHandle sh;


    public MainPage()
    {
        InitializeComponent();
        vb = new VideoBuffer(cameraView,lblFramesSaved,lblMinSaved);
        LoadSettings();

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

    private void OnRecordingClick(object sender, EventArgs args)
    {
        if (vb.CheckIfRecording())
        {

            vb.SetRecordStatus(false);

            btnRecord.Text = "Start";
            btnRecord.BackgroundColor = Colors.Red;
            btnRecord.BorderColor = Colors.Red;
            return;
        }
        try
        {
            vb.Start();

            btnRecord.Text = "Stop";
            btnRecord.BackgroundColor = Colors.LawnGreen;
            btnRecord.BorderColor = Colors.LawnGreen;
        }
        catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    private async void OnSaveClick(object sender, EventArgs args)
    {
        if (!vb.CheckIfRecording()) { await DisplayAlert("Speichern nicht möglich.", "Es läuft derzeit keine Aufnahme, so das ein Speichervorgang ausgeführt werden kann.", "OK"); return; };
        try
        {
            await vb.SaveVideoFile(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos));

            await DisplayAlert("Speichern erfolgt.", "Aufnahme wurde gespeichert.\n" + FileSystem.AppDataDirectory, "OK");

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    private async void OnDirectoryClickAsync(object sender, EventArgs args)
    {
        if (await PermissionHandler.ReqStorageReadPermissionAsync())
        {
            try
            {
                string directoryPath = FileSystem.AppDataDirectory;

                if (Directory.Exists(directoryPath))
                {
                    var file = await FilePicker.PickAsync(new PickOptions
                    {
                        PickerTitle = "Select Directory",
                        FileTypes = FilePickerFileType.Videos
                    });
                }
                else
                {
                    await DisplayAlert("Error", "Directory does not exist.", "OK");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }

    private void LoadSettings()
    {
        this.sh = new SettingsHandle();
        lblFPS.Text = "FPS: " + this.sh.getFpsByIndex(this.sh.getFPSIndex());
        lblAufloesung.Text = "Resolution: " + this.sh.getResByIndex(this.sh.getResIndex()) + "p";
        lblBuffer.Text = "Length: " + this.sh.getBufferByIndex(this.sh.getBufferIndex()) + " Min";
    }
}
