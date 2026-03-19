# Guía de Integración Avanzada

## Integración con Whisper - Pasos Detallados

### 1. Instalación de Whisper

```bash
# Instalar OpenAI Whisper
pip install openai-whisper

# Esto descargará el modelo automáticamente la primera vez
# Modelos disponibles: tiny, base, small, medium, large
# Recomendación: base (140 MB) para balance velocidad/calidad
```

### 2. Configurar el servicio de transcripción

Existen dos enfoques:

#### Opción A: Proceso Python Externo (Actual - Recomendada)

Ventajas:
- Aislado en proceso separado
- Menor consumo de memoria en C#
- Fácil de actualizar Whisper sin recompilar

```csharp
// En App.xaml.cs, cambiar:
services.AddSingleton<ISpeechToTextService, AdvancedSpeechToTextService>();
```

#### Opción B: Integración Nativa con Whisper.NET

```bash
dotnet add package Whisper.net
```

```csharp
// Implementar ISpeechToTextService usando Whisper.NET
public class WhisperNetService : ISpeechToTextService
{
    private WhisperFactory _factory;
    
    public async Task TranscribeAudioAsync(byte[] audioData, int sampleRate)
    {
        var processor = _factory.CreateBuilder()
            .WithModelName("base")
            .Build();
        
        var transcription = await processor.GetTextAsync(audioData);
        // Procesar resultado...
    }
}
```

### 3. Pipeline de Audio en Tiempo Real

La captura de audio se organiza así:

```
Micrófono (16kHz, mono)
    ↓
AudioCaptureService (NAudio)
    ↓
Buffer de audio (chunks de 400ms)
    ↓
SpeechToTextService
    ↓
Whisper transcripción
    ↓
TranslationService (opcional)
    ↓
SubtitleOverlay (UI)
```

### 4. Optimizaciones Recomendadas

#### Para mejorar la precisión:
- Aumentar duración del chunk: 1-2 segundos
- Usar modelo "small" en lugar de "base"
- Agregar post-procesamiento de texto

```csharp
// Ejemplo de post-procesamiento
private string CleanTranscription(string text)
{
    // Remover espacios múltiples
    text = Regex.Replace(text, @"\s+", " ");
    
    // Capitalizar primera letra
    if (text.Length > 0)
        text = char.ToUpper(text[0]) + text.Substring(1);
    
    return text;
}
```

#### Para mejorar la velocidad:
- Usar modelo "tiny" (39 MB)
- Ejecutar en GPU si está disponible
- Procesar chunks en paralelo

### 5. Manejo de Errores en Transcripción

```csharp
try
{
    // Intentar transcripción
}
catch (FileNotFoundException)
{
    // Whisper no está instalado
    ErrorOccurred?.Invoke(this, "Instala Whisper: pip install openai-whisper");
}
catch (InvalidOperationException)
{
    // Python no está disponible
    ErrorOccurred?.Invoke(this, "Instala Python 3.8+");
}
catch (OperationCanceledException)
{
    // Transcripción cancelada por usuario
}
```

### 6. Captura de Audio del Sistema (WASAPI)

Para capturar audio del sistema (no solo micrófono):

```csharp
// Agregar a Services/
public class WasapiLoopbackService : IAudioCaptureService
{
    private WasapiLoopbackCapture _loopbackCapture;
    
    public async Task StartCapturingAsync()
    {
        _loopbackCapture = new WasapiLoopbackCapture();
        _loopbackCapture.DataAvailable += OnDataAvailable;
        _loopbackCapture.StartRecording();
    }
}
```

Requiere:
```xml
<PackageReference Include="NAudio" Version="2.2.1" />
```

### 7. Testing de Servicios

Crear un mock para testing:

```csharp
public class MockSpeechToTextService : ISpeechToTextService
{
    public event EventHandler<TranscriptionResult>? TranscriptionCompleted;
    public event EventHandler<string>? ErrorOccurred;
    public bool IsRunning { get; set; }
    
    public async Task TranscribeAudioAsync(byte[] audioData, int sampleRate)
    {
        await Task.Delay(100); // Simular latencia
        TranscriptionCompleted?.Invoke(this, new TranscriptionResult
        {
            Text = "Texto transcrito de prueba",
            DetectedLanguage = "es"
        });
    }
    
    public Task StartContinuousTranscriptionAsync() => Task.CompletedTask;
    public Task StopContinuousTranscriptionAsync() => Task.CompletedTask;
}
```

### 8. Configuración avanzada de Whisper

Parámetros del script Python:

```bash
# En whisper_wrapper.py
result = model.transcribe(
    audio_path,
    language="es",              # Especificar idioma
    task="transcribe",          # O "translate"
    verbose=False,              # Sin logs
    temperature=0.0,            # Determinístico
    best_of=1,                  # No probar múltiples
    beam_size=5,                # Balance precisión/velocidad
    patience=1.0
)
```

### 9. Métricas de Rendimiento

Para medir performance:

```csharp
private readonly Stopwatch _timer = new();

public async Task TranscribeAudioAsync(byte[] audioData, int sampleRate)
{
    _timer.Start();
    await RunTranscriptionAsync(audioData, sampleRate);
    _timer.Stop();
    
    Console.WriteLine($"Transcripción: {_timer.ElapsedMilliseconds}ms");
    _timer.Reset();
}
```

### 10. Próximas Mejoras

- [ ] Caché de transcripciones recientes
- [ ] Predicción de texto basada en contexto
- [ ] Integración con modelos de traducción local
- [ ] Visualización de espectrograma de audio
- [ ] Grabación de audio para debugging
- [ ] API REST para control remoto
