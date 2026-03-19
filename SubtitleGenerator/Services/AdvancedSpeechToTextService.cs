using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using SubtitleGenerator.Models;

namespace SubtitleGenerator.Services
{
    /// <summary>
    /// Servicio de transcripción mejorado que integra Whisper como proceso externo.
    /// Este archivo muestra cómo expandir la implementación actual.
    /// </summary>
    public class AdvancedSpeechToTextService : ISpeechToTextService
    {
        private Process? _whisperProcess;
        private CancellationTokenSource? _cancellationTokenSource;
        private Queue<byte[]> _audioQueue;
        private string _whisperScriptPath;

        public event EventHandler<TranscriptionResult>? TranscriptionCompleted;
        public event EventHandler<string>? ErrorOccurred;

        public bool IsRunning { get; private set; }

        public AdvancedSpeechToTextService()
        {
            _audioQueue = new Queue<byte[]>();
            _whisperScriptPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "..",
                "..",
                "whisper_wrapper.py"
            );
        }

        public async Task TranscribeAudioAsync(byte[] audioData, int sampleRate)
        {
            await Task.Run(() =>
            {
                _audioQueue.Enqueue(audioData);
            });
        }

        public async Task StartContinuousTranscriptionAsync()
        {
            if (IsRunning) return;

            IsRunning = true;
            _cancellationTokenSource = new CancellationTokenSource();

            // Simular procesamiento de audio en tiempo real
            await Task.Run(async () =>
            {
                while (IsRunning && !_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    if (_audioQueue.Count > 0)
                    {
                        var audioData = _audioQueue.Dequeue();
                        // Aquí llamarías a Whisper
                        await ProcessAudioWithWhisperAsync(audioData);
                    }
                    await Task.Delay(100);
                }
            }, _cancellationTokenSource.Token);
        }

        public async Task StopContinuousTranscriptionAsync()
        {
            IsRunning = false;
            _cancellationTokenSource?.Cancel();
            _whisperProcess?.Kill();
            await Task.CompletedTask;
        }

        /// <summary>
        /// Procesa audio con Whisper ejecutando un proceso Python
        /// </summary>
        private async Task ProcessAudioWithWhisperAsync(byte[] audioData)
        {
            try
            {
                // Guardar audio temporalmente
                string tempAudioFile = Path.Combine(Path.GetTempPath(), $"audio_{Guid.NewGuid()}.wav");
                
                // Escribir archivo WAV (simplificado - en producción use NAudio)
                await File.WriteAllBytesAsync(tempAudioFile, audioData);

                // Ejecutar Whisper
                var result = await ExecuteWhisperAsync(tempAudioFile, "es");

                if (result != null)
                {
                    TranscriptionCompleted?.Invoke(this, result);
                }

                // Limpiar
                File.Delete(tempAudioFile);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
            }
        }

        /// <summary>
        /// Ejecuta el script de Whisper y parsea el resultado JSON
        /// </summary>
        private async Task<TranscriptionResult?> ExecuteWhisperAsync(string audioFilePath, string language)
        {
            try
            {
                var processInfo = new ProcessStartInfo
                {
                    FileName = "python",
                    Arguments = $"\"{_whisperScriptPath}\" \"{audioFilePath}\" {language}",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(processInfo))
                {
                    if (process == null) return null;

                    string output = await process.StandardOutput.ReadToEndAsync();
                    await process.WaitForExitAsync();

                    // Parsear JSON
                    var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var jsonResult = JsonSerializer.Deserialize<dynamic>(output, jsonOptions);

                    // Convertir al modelo de TranscriptionResult
                    return new TranscriptionResult
                    {
                        Text = output, // Cambiar según estructura del JSON
                        DetectedLanguage = language,
                        Confidence = 0.95f
                    };
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Error ejecutando Whisper: {ex.Message}");
                return null;
            }
        }
    }
}
