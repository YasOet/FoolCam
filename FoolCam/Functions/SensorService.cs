using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoolCam.Functions
{
    class SensorService
    {

        private double _currentSpeedX = 0;
        private double _currentSpeedY = 0;
        private double _currentSpeedZ = 0;
        private double _currentSpeed = 0;


        private const double TimeInterval = 0.5;
        private DateTime _timeStamp;


        public SensorService()
        {
            Accelerometer.ReadingChanged += Accelerometer_ReadingChanged;
            Accelerometer.Start(SensorSpeed.UI);
            _timeStamp = DateTime.Now;
        }

        private void Accelerometer_ReadingChanged(object sender,AccelerometerChangedEventArgs e)
        {
            var accel = e.Reading.Acceleration;

            var curTime = DateTime.Now;
            var timeElapse = (curTime - _timeStamp).TotalSeconds;

            if(timeElapse > TimeInterval)
            {
                timeElapse = TimeInterval;
            }

            var tmpSpeedX = accel.X * timeElapse;
            var tmpSpeedY = accel.Y * timeElapse;
            var tmpSpeedZ = accel.Z * timeElapse;

            if (Math.Abs(tmpSpeedX) < 0.1) { tmpSpeedX = 0; }
            if (Math.Abs(tmpSpeedY) < 0.1) { tmpSpeedY = 0; }
            if (Math.Abs(tmpSpeedZ) < 0.1) { tmpSpeedZ = 0; }

            _currentSpeedX += tmpSpeedX;
            _currentSpeedY += tmpSpeedY;
            _currentSpeedZ += tmpSpeedZ;

            _currentSpeed = Math.Sqrt(Math.Pow(_currentSpeedX, 2) + Math.Pow(_currentSpeedY, 2) + Math.Pow(_currentSpeedZ, 2));

            //Console.WriteLine($"X: {_currentSpeedX} m/s | Y: {_currentSpeedY} m/s | Z: {_currentSpeedZ} m/s");
            Console.WriteLine($"X: {accel.X} m/s | Y: {accel.Y} m/s | Z: {accel.Z} m/s");
            //Console.WriteLine($"Aktuelle Geschwindigkeit: {_currentSpeed} m/s");

            _timeStamp = curTime;


        }

        public double getSpeed() { return Math.Abs(_currentSpeed); }
        public double getSpeedInKmH() { return Math.Abs(_currentSpeed) * 3.6; }

        public void Stop()
        {
            Accelerometer.Stop();
        }
    }
}
