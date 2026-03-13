using Automation.BDaq;
using System;
using System.Threading;

namespace LJ_Unity
{
    public class AdvantechAIService : IDisposable
    {
        private readonly InstantAiCtrl _aiController;
        private Thread _acquisitionThread;
        private bool _isRunning;

        public event Action<double[]> OnDataAcquired;

        public AdvantechAIService(string deviceDesc, string profilePath)
        {
            _aiController = new InstantAiCtrl
            {
                SelectedDevice = new DeviceInformation(deviceDesc)
            };

            var errorCode = _aiController.LoadProfile(profilePath);
            if (BioFailed(errorCode))
            {
                throw new Exception($"设备初始化失败: {errorCode}");
            }
        }

        public void StartAcquisition(int startChannel, int channelCount, int intervalMs)
        {
            if (_isRunning) return;

            _isRunning = true;
            _acquisitionThread = new Thread(() =>
            {
                var buffer = new double[channelCount];
                while (_isRunning)
                {
                    var errorCode = _aiController.Read(startChannel, channelCount, buffer);
                    if (!BioFailed(errorCode))
                    {
                        OnDataAcquired?.Invoke((double[])buffer.Clone());
                    }
                    Thread.Sleep(intervalMs);
                }
            });
            _acquisitionThread.Start();
        }

        public void Dispose()
        {
            _isRunning = false;
            _acquisitionThread?.Join(1000);
            _aiController?.Dispose();
        }

        private static bool BioFailed(ErrorCode err)
        {
            return err < ErrorCode.Success && err >= ErrorCode.ErrorHandleNotValid;
        }
    }
}