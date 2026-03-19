using NAudio.Wave;
using SubtitleGenerator.Models;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace SubtitleGenerator.Services
{
    public class AudioCaptureService : IAudioCaptureService, IDisposable
    {
        private IWaveIn? _waveInDevice;
        private WaveFileWriter? _waveFileWriter;
        private readonly ConcurrentQueue<byte[]> _audioBuffer;
        private CancellationTokenSource? _cancellationTokenSource;
        private int _deviceIndex = 0;

        public event EventHandler<AudioDataEventArgs>? AudioDataCaptured;
        public event EventHandler<string>? ErrorOccurred;

        public bool IsCapturing { get; private set; }

        public AudioCaptureService()
        {
            _audioBuffer = new ConcurrentQueue<byte[]>();
        }

        public List<string> GetAvailableDevices()
        {
#if WINDOWS
            var devices = new List<string>();
            for (int i = 0; i < WaveIn.DeviceCount; i++)
            {
                var caps = WaveIn.GetCapabilities(i);
                devices.Add($"{i}: {caps.ProductName}");
            }
            return devices;
#else
            // Para macOS/Linux, devolver dispositivos mock por ahora
            return new List<string> { "0: Default Microphone (Mock)" };
#endif
        }

        public void SelectDevice(int deviceIndex)
        {
#if WINDOWS
            if (deviceIndex >= 0 && deviceIndex < WaveIn.DeviceCount)
            {
                _deviceIndex = deviceIndex;
            }
#else
            // En macOS/Linux, solo aceptar índice 0 por ahora
            if (deviceIndex == 0)
            {
                _deviceIndex = deviceIndex;
            }
#endif
        }

        public async Task StartCapturingAsync()
        {
            try
            {
                if (IsCapturing) return;

                _cancellationTokenSource = new CancellationTokenSource();

#if WINDOWS
                _waveInDevice = new WaveInEvent
                {
                    DeviceNumber = _deviceIndex,
                    WaveFormat = new WaveFormat(16000, 16, 1) // 16kHz, 16-bit, mono
                };

                _waveInDevice.DataAvailable += OnDataAvailable;

                IsCapturing = true;
                _waveInDevice.StartRecording();
#else
                // En macOS/Linux, simular captura con datos mock
                IsCapturing = true;
#endif

                // Simular captura continua
                await Task.Run(() =>
                {
                    while (IsCapturing && !_cancellationTokenSource.Token.IsCancellationRequested)
                    {
                        Task.Delay(100).Wait();
                    }
                }, _cancellationTokenSource.Token);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Error iniciando captura: {ex.Message}");
            }
        }

        public async Task StopCapturingAsync()
        {
            try
            {
                if (!IsCapturing) return;

                IsCapturing = false;
#if WINDOWS
                _waveInDevice?.StopRecording();
#endif
                _cancellationTokenSource?.Cancel();

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Error deteniendo captura: {ex.Message}");
            }
        }

        private void OnDataAvailable(object? sender, WaveInEventArgs e)
        {
            // Copiar datos de audio al buffer
            var buffer = new byte[e.BytesRecorded];
            Array.Copy(e.Buffer, buffer, e.BytesRecorded);
            _audioBuffer.Enqueue(buffer);

            // Disparar evento de audio capturado
            AudioDataCaptured?.Invoke(this, new AudioDataEventArgs
            {
                Data = buffer,
                SampleRate = 16000,
                ChannelCount = 1
            });
        }

        public void Dispose()
        {
#if WINDOWS
            _waveInDevice?.Dispose();
#endif
            _waveFileWriter?.Dispose();
            _cancellationTokenSource?.Dispose();
        }
    }
}
