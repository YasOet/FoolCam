using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System.Timers;

public class VideoBuffer
{
    private const int MaxBufferSize = 5 * 60 * 1000; // Maximal 5 Minuten in Millisekunden
    private const int CleanupInterval = 5 * 1000; // Überprüfung alle 1 Minute

    private List<byte[]> buffer;
    private System.Timers.Timer cleanupTimer;

    public VideoBuffer()
    {
        buffer = new List<byte[]>();
        cleanupTimer = new System.Timers.Timer(CleanupInterval);
        cleanupTimer.Elapsed += CleanupTimer_Elapsed;
        cleanupTimer.Start();
    }

    public void AddData(byte[] data)
    {
        buffer.Add(data);
        CleanupBuffer();
    }

    public byte[] GetBufferedData()
    {
        byte[] concatenatedData = ConcatenateBuffer();
        return concatenatedData;
    }

    private void CleanupBuffer()
    {
        int totalSize = CalculateTotalSize();
        while (totalSize > MaxBufferSize)
        {
            if (buffer.Count > 0)
            {
                buffer.RemoveAt(0);
                totalSize = CalculateTotalSize();
            }
            else
            {
                break;
            }
        }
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

    private void CleanupTimer_Elapsed(object sender, ElapsedEventArgs e)
    {
        CleanupBuffer();
    }

}
