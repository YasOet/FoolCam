using Microsoft.Maui.Platform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoolCam.Pages
{
    class SettingsHandle
    {
        private int fpsIndex = 1;
        private int resolutionIndex = 5;
        private int bufferTimerIndex = 0;
        private bool autoSave = true;

        private int[] bufferList = { 5, 15, 20, 25, 30, 45, 50, 55, 60 };
        private int[] fpsList = { 15, 30 };
        private int[] resolutions = { 144, 240, 360, 480, 720, 1080, 1440 };



        public SettingsHandle() { }

        // FPS
        public void setFpsIndex(int index)
        {
            if (index < 0) return;
            if (index >= fpsList.Length) return;
            fpsIndex = index;
            SaveSettings();
        }
        public int getFPSByIndex(int index)
        {
            if (index >= fpsList.Length) return -1;
            if (index < 0) return -1;
            return fpsList[index];
        }
        public int getFPSIndex()
        {
            return fpsIndex;
        }
        // RESOLUTION
        public void setResIndex(int index)
        {
            if (index < 0) return;
            if (index >= resolutions.Length) return;
            resolutionIndex = index;
            SaveSettings();
        }
        public int getResByIndex(int index)
        {
            if (index >= resolutions.Length) return -1;
            if (index < 0) return -1;
            return resolutions[index];
        }
        public int getResIndex()
        {
            return resolutionIndex;
        }
        // BUFFERTIMER
        public void setBufferIndex(int index)
        {
            if (index < 0) return;
            if (index >= bufferList.Length) return;
            resolutionIndex = index;
            SaveSettings();
        }
        public int getBufferByIndex(int index)
        {
            if (index >= bufferList.Length) return -1;
            if (index < 0) return -1;
            return bufferList[index];
        }
        public int getBufferIndex()
        {
            return bufferTimerIndex;
        }

        // AUTOSAVE
        public void setAutoSaveState(bool state)
        {
            autoSave = state;
            SaveSettings();
        }
        public bool getAutoSaveState() { return autoSave; }

        // SAVE SETTINGS IN FILE

        private void SaveSettings() { }

        public static SettingsHandle LoadSettings() { return new SettingsHandle(); }
    }
}
