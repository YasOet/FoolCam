using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System.Timers;
using Camera.MAUI;
using Microsoft.Maui.Controls;
using Xabe.FFmpeg;
using FoolCam;

public class VideoBuffer
{
    private const int MaxBufferSize = 1 * 10 * 1000; // Maximal 5 Minuten in Millisekunden
    private const int fps = 120; // FRAME PER SECOND

    private SettingsHandle sh;
    private List<byte[]> buffer;
    private List<long> unixTimestamp;
    private bool record = false;
    private CameraView cv;
    private Label lblfs;
    private Label lblms;

    public VideoBuffer(CameraView cv, Label lblfs, Label lblms)
    {
        sh = new SettingsHandle();
        this.buffer = new List<byte[]>();
        this.unixTimestamp = new List<long>();
        this.cv = cv;
        this.lblfs = lblfs;
        this.lblms = lblms;
    }

    public void Start()
    {
        this.record = true;

        UpdateCameraView(this.cv);
        CleanupBuffer();
    }

    public void AddData(byte[] data,long timestamp)
    {
        buffer.Add(data);
        unixTimestamp.Add(timestamp);
    }

    private async void UpdateCameraView(CameraView cv)
    {
        while (record)
        {
            var screenshot = await cv.CaptureAsync();
            if (screenshot != null)
            {
                using (var stream = await screenshot.OpenReadAsync())
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await stream.CopyToAsync(memoryStream);
                        this.AddData(memoryStream.ToArray(), DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
                    }
                }
            }

            await Task.Delay(1000 / this.sh.getFpsByIndex(this.sh.getFPSIndex()));
        }
    }

    private async void CleanupBuffer()
    {
        int totalSize = CalculateTotalSize();

        while(record)
        {
            lblfs.Text = "" + buffer.Count;
            lblms.Text = "" + (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - unixTimestamp[0]);
            if (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - unixTimestamp[0] > this.sh.getBufferByIndex(this.sh.getBufferIndex()) /* *60*/ * 1000)
            {
                unixTimestamp.RemoveAt(0);
                buffer.RemoveAt(0);
            }
            await Task.Delay(1000 / this.sh.getFpsByIndex(this.sh.getFPSIndex()));
        }
    }

    public byte[] GetBufferedData()
    {
        byte[] concatenatedData = ConcatenateBuffer();
        return concatenatedData;
    }

    private int CalculateTotalSize()
    {
        int totalSize = 0;
        foreach (var data in buffer)
        {
            totalSize += data.Length;
        }
        return totalSize;
    }

    private byte[] ConcatenateBuffer()
    {
        byte[] concatenatedData = new byte[CalculateTotalSize()];
        int offset = 0;
        foreach (var data in buffer)
        {
            Buffer.BlockCopy(data, 0, concatenatedData, offset, data.Length);
            offset += data.Length;
        }
        return concatenatedData;
    }

    public async Task SaveVideoFile(string path)
    {

        lblfs.Text = "" + path;
        var filePath = Path.Combine(Path.GetTempPath(), "frames");
        Directory.CreateDirectory(filePath);

        for (int i = 0; i < buffer.Count; i++)
        {
            string frameFilePath = Path.Combine(filePath, $"frame_{i:D5}.jpg");
            await File.WriteAllBytesAsync(frameFilePath, buffer[i]);
        }

        var conversion = FFmpeg.Conversions.New();

        foreach (var frameFilePath in Directory.GetFiles(filePath, "frame_*.jpg"))
        {
            conversion.AddParameter($"-i {frameFilePath}");
        }

        conversion.SetOutput(path);

        conversion.AddParameter("-r " + this.sh.getFpsByIndex(this.sh.getFPSIndex())); //  fps

        await conversion.Start();

        Directory.Delete(filePath, true);
    }

    /*
    private async Task SaveVideoToFile(byte[] videoData)
    {
        var fileName = "FoolCam_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + "_" + DateTime.Now.Hour + "_" + DateTime.Now.Minute + "_" + DateTime.Now.Second + "_" + DateTime.Now.Millisecond + ".mp4";
        var filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);

        using (var fileStream = File.Create(filePath))
        {
            await fileStream.WriteAsync(videoData, 0, videoData.Length);
        }
    }
    */
    public void SetRecordStatus(bool status)
    {
        if (!status)
        {
            this.buffer.Clear();
            this.unixTimestamp.Clear();
        }
        this.record = status;
    }

    public bool CheckIfRecording() { return record; }
}
