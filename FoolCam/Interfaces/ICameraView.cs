namespace FoolCam.Interfaces;

public interface ICameraView
{
    LayoutOptions VerticalOptions { get; set; }
    LayoutOptions HorizontalOptions { get; set; }
    void StartRecording();
    void StopRecording();

}