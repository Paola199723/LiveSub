using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using SubtitleGenerator.Models;

namespace SubtitleGenerator.Services
{
    public interface IAudioDeviceService
    {
        Task<List<AudioDevice>> GetAudioDevicesAsync();
    }

    public class AudioDeviceService : IAudioDeviceService
    {
        public async Task<List<AudioDevice>> GetAudioDevicesAsync()
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "python",
                    Arguments = "/Users/paolacasadiegos/Downloads/generadorDesubtitulos/list_devices.py",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                
                using var process = Process.Start(startInfo);
                if (process == null)
                {
                    throw new Exception("No se pudo iniciar el proceso de Python.");
                }

                var output = await process.StandardOutput.ReadToEndAsync();
                var error = await process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();
                                // 🔥 AQUÍ van los logs
                Console.WriteLine("===== OUTPUT =====");
                Console.WriteLine(output);

                Console.WriteLine("===== ERROR =====");
                Console.WriteLine(error);
                if (process.ExitCode != 0)
                {
                    throw new Exception($"Error al ejecutar el script Python: {error}");
                }

                var devices = JsonSerializer.Deserialize<List<AudioDevice>>(output);
                return devices ?? new List<AudioDevice>();
            }
            catch (Exception ex)
            {
                // Log error or handle
                Console.WriteLine($"Error al obtener dispositivos de audio: {ex.Message}");
                return new List<AudioDevice>();
            }
        }
    }
}