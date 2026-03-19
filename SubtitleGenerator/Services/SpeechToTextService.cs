using SubtitleGenerator.Models;
using System;
using System.Diagnostics;
using System.IO;

namespace SubtitleGenerator.Services
{
    public class SpeechToTextService : ISpeechToTextService
    {
        private Process? _pythonProcess;
        private CancellationTokenSource? _cancellationTokenSource;
        private string _pythonScriptPath;
        private Queue<byte[]> _audioBuffer;

        public event EventHandler<TranscriptionResult>? TranscriptionCompleted;
        public event EventHandler<string>? ErrorOccurred;

        public bool IsRunning { get; private set; }

        public SpeechToTextService()
        {
            _audioBuffer = new Queue<byte[]>();
            _pythonScriptPath = GetWhisperScriptPath();
        }

        public async Task TranscribeAudioAsync(byte[] audioData, int sampleRate)
        {
            try
            {
                // Simular transcripción - en la práctica, esto enviaría el audio a Whisper
                // y esperaría el resultado

                var result = await RunWhisperTranscriptionAsync(audioData, sampleRate);
                TranscriptionCompleted?.Invoke(this, result);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Error en transcripción: {ex.Message}");
            }
        }

        public async Task StartContinuousTranscriptionAsync()
        {
            try
            {
                if (IsRunning) return;

                IsRunning = true;
                _cancellationTokenSource = new CancellationTokenSource();

                // Iniciar proceso de transcripción continua
                await Task.Run(() =>
                {
                    while (IsRunning && !_cancellationTokenSource.Token.IsCancellationRequested)
                    {
                        Task.Delay(500).Wait();
                    }
                }, _cancellationTokenSource.Token);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Error iniciando transcripción: {ex.Message}");
            }
        }

        public async Task StopContinuousTranscriptionAsync()
        {
            try
            {
                IsRunning = false;
                _cancellationTokenSource?.Cancel();
                _pythonProcess?.Kill();
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Error deteniendo transcripción: {ex.Message}");
            }
        }

        private async Task<TranscriptionResult> RunWhisperTranscriptionAsync(byte[] audioData, int sampleRate)
        {
            return await Task.FromResult(new TranscriptionResult
            {
                Text = "[Transcripción simulada - Conecta Whisper aquí]",
                DetectedLanguage = "es-ES",
                Confidence = 0.95f,
                Duration = TimeSpan.FromSeconds(audioData.Length / (float)sampleRate)
            });
        }

        private string GetWhisperScriptPath()
        {
            // Ruta donde colocaremos el script de Python para Whisper
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(basePath, "whisper_wrapper.py");
        }
    }
}
