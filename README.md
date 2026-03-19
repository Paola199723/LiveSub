# Generador de Subtítulos en Tiempo Real

Aplicación de escritorio en C# con WPF que genera subtítulos en tiempo real a partir del audio del micrófono o del sistema, utilizando reconocimiento de voz con Whisper.

## 🎯 Características

- **Reconocimiento de voz en tiempo real**: Captura audio del micrófono y transcribe con Whisper
- **Detección automática de idioma**: Detecta entre español, inglés y otros idiomas
- **Traducción bidireccional**: Traduce entre español → inglés y viceversa
- **Ventana flotante**: Overlay minimalista y no invasivo con subtítulos
- **Arquitectura limpia (MVVM)**: Código escalable y mantenible
- **Interfaz moderna**: Tema oscuro con iconos y buen UX

## 📋 Requisitos

### Sistema
- **Windows 7 o superior** (con .NET 8 Runtime)
- **Micrófono** funcional
- **Python 3.8+** (para ejecutar Whisper)

### Dependencias .NET
- .NET 8 SDK (para desarrollo)
- Paquetes NuGet (especificados en `.csproj`):
  - NAudio 2.2.1
  - Microsoft.Extensions.DependencyInjection
  - Microsoft.Extensions.Logging
  - CommunityToolkit.Mvvm

### Dependencias Python (para Whisper)
```bash
pip install openai-whisper pyaudio numpy
```

## 🚀 Instalación y Uso

### 1. Clonar o descargar el proyecto
```bash
cd generadorDesubtitulos
```

### 2. Instalar dependencias Python
```bash
pip install -r requirements.txt
```

### 3. Abrir el proyecto en Visual Studio o VS Code
```bash
# Con Visual Studio
start SubtitleGenerator.sln

# O con dotnet CLI
dotnet build SubtitleGenerator/SubtitleGenerator.csproj
```

### 4. Ejecutar la aplicación
```bash
dotnet run --project SubtitleGenerator/
```

## 📁 Estructura del Proyecto

```
SubtitleGenerator/
├── Views/                      # Ventanas WPF
│   ├── SettingsWindow.xaml    # Ventana de configuración
│   └── SubtitleOverlayWindow.xaml  # Ventana flotante
│
├── ViewModels/                # Lógica de presentación (MVVM)
│   ├── SettingsViewModel.cs
│   └── SubtitleOverlayViewModel.cs
│
├── Services/                  # Servicios de negocio
│   ├── IAudioCaptureService.cs
│   ├── AudioCaptureService.cs
│   ├── ISpeechToTextService.cs
│   ├── SpeechToTextService.cs
│   ├── ITranslationService.cs
│   ├── TranslationService.cs
│   ├── ILanguageDetectionService.cs
│   └── LanguageDetectionService.cs
│
├── Models/                    # Modelos de datos
│   └── Models.cs
│
├── Utilities/                 # Utilidades y helpers
│   ├── RelayCommand.cs        # Comando para MVVM
│   └── ViewModelBase.cs       # Base para ViewModels
│
├── App.xaml                   # Configuración de aplicación
├── App.xaml.cs               # Logic de aplicación
└── SubtitleGenerator.csproj  # Definición del proyecto

whisper_wrapper.py            # Script Python para Whisper
requirements.txt              # Dependencias Python
README.md                      # Este archivo
```

## ⚙️ Configuración

### Ventana de Configuración

La aplicación principal te permite:

1. **Seleccionar dispositivo de audio**: Elige tu micrófono
2. **Idioma de origen**: Auto-detectar, Español o Inglés
3. **Modo**: Mantener idioma original o Traducir
4. **Velocidad**: Ajusta el intervalo de actualización (100-2000 ms)
5. **Tamaño de ventana**: Redimensiona el ancho de la ventana flotante
6. **Opacidad**: Controla la transparencia

### Ventana Flotante

- Está siempre al frente (TopMost)
- Draggable: Haz clic y arrastra para mover
- Redimensionable: Puedes cambiar el ancho desde configuración
- Botón X: Cierra la ventana
- Muestra idioma detectado

## 🔧 Integración con Whisper

### Opción 1: Proceso Python Externo (Recomendado)

La aplicación ejecuta el script `whisper_wrapper.py` como un proceso externo:

```csharp
// En SpeechToTextService.cs
private async Task<TranscriptionResult> RunWhisperTranscriptionAsync(byte[] audioData, int sampleRate)
{
    // El código aquí ejecutaría el proceso Python
    // y recibiría la transcripción en formato JSON
}
```

### Opción 2: Librería de Whisper en .NET (Futuro)

Se puede integrar `Whisper.net` para tener Whisper nativamente en .NET:

```bash
dotnet add package Whisper.net
```

## 🐛 Troubleshooting

### "No se detecta el micrófono"
- Verifica que tu micrófono esté conectado y habilitado en Windows
- Actualiza los drivers de audio
- Haz clic en "Actualizar" en la ventana de configuración

### "Error en la transcripción con Whisper"
- Verifica que Python esté instalado: `python --version`
- Instala Whisper: `pip install openai-whisper`
- Verifica que el archivo `whisper_wrapper.py` está en el directorio correcto

### "La ventana flotante desaparece"
- Asegúrate de que "Always on Top" está habilitado en el código
- Si otro programa lo interfiere, intenta cambiar el Z-order

## 📚 Próximas Características

- [ ] Captura de audio del sistema (WASAPI loopback)
- [ ] Historial de subtítulos
- [ ] Guardar transcripciones en SRT/VTT
- [ ] Integración con modelos de traducción locales
- [ ] Temas personalizables
- [ ] Soporte para más idiomas
- [ ] Atajos de teclado globales

## 🛠️ Desarrollo

### Agregar un nuevo servicio

1. Crea la interfaz en `Services/ServiceInterfaces.cs`
2. Implementa la clase en `Services/`
3. Registra en `App.xaml.cs` en el método `ConfigureServices`

### Modificar la UI

- Edita los archivos `.xaml` en `Views/`
- Los ViewModels están en `ViewModels/`
- Usa binding de MVVM: `{Binding PropertyName}`

### Testing

Para agregar tests unitarios:

```bash
dotnet new xunit -n SubtitleGenerator.Tests
dotnet add SubtitleGenerator.Tests/SubtitleGenerator.Tests.csproj reference SubtitleGenerator/SubtitleGenerator.csproj
```

## 📄 Licencia

Este proyecto es de código abierto bajo licencia MIT.

## 👨‍💻 Autor

Creado con ❤️ para facilitar la generación de subtítulos en tiempo real.

## 🤝 Contribuciones

¡Las contribuciones son bienvenidas! Por favor:

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/amazing-feature`)
3. Commit tus cambios (`git commit -m 'Add amazing feature'`)
4. Push a la rama (`git push origin feature/amazing-feature`)
5. Abre un Pull Request

---

**Nota**: Este es un proyecto base escalable. Puedes personalizarlo según tus necesidades específicas.
