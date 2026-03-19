# 📑 Índice del Proyecto - Generador de Subtítulos

## 📁 Estructura de Archivos Completa

```
generadorDesubtitulos/
│
├── 📄 README.md                          ← LEER PRIMERO: Documentación completa
├── 📄 QUICKSTART.md                      ← Inicio rápido en 5 minutos ⚡
├── 📄 ARCHITECTURE.md                    ← Explica MVVM y servicios 🏗️
├── 📄 INTEGRATION_GUIDE.md                ← Integración con Whisper 🔧
├── 📄 ARCHITECTURE_DIAGRAM.txt            ← Diagrama visual ASCII 📊
├── 📄 INDEX.md                           ← Este archivo 📍
│
├── 📄 SubtitleGenerator.sln              ← Solución Visual Studio
├── 📄 requirements.txt                   ← Dependencias Python
├── 📄 whisper_wrapper.py                 ← Script Python para Whisper
│
├── 🔵 SubtitleGenerator/                 ← PROYECTO PRINCIPAL
│   ├── 📄 SubtitleGenerator.csproj       ← Configuración del proyecto
│   │
│   ├── 📂 Views/                         ← VENTANAS WPF
│   │   ├── 📄 SettingsWindow.xaml        ← Ventana de configuración
│   │   ├── 📄 SettingsWindow.xaml.cs     ← Code-behind
│   │   ├── 📄 SubtitleOverlayWindow.xaml  ← Ventana flotante
│   │   └── 📄 SubtitleOverlayWindow.xaml.cs ← Code-behind
│   │
│   ├── 📂 ViewModels/                    ← LÓGICA DE PRESENTACIÓN (MVVM)
│   │   ├── 📄 SettingsViewModel.cs       ← ViewModel de configuración
│   │   └── 📄 SubtitleOverlayViewModel.cs ← ViewModel de subtítulos
│   │
│   ├── 📂 Services/                      ← SERVICIOS DE NEGOCIO
│   │   ├── 📄 ServiceInterfaces.cs       ← Interfaces de servicios
│   │   ├── 📄 AudioCaptureService.cs     ← Captura de audio
│   │   ├── 📄 SpeechToTextService.cs     ← Transcripción con Whisper
│   │   ├── 📄 TranslationService.cs      ← Traducción
│   │   ├── 📄 LanguageDetectionService.cs ← Detección de idioma
│   │   └── 📄 AdvancedSpeechToTextService.cs ← Versión mejorada (ejemplo)
│   │
│   ├── 📂 Models/                        ← MODELOS DE DATOS
│   │   └── 📄 Models.cs                  ← Clases de datos
│   │
│   ├── 📂 Utilities/                     ← UTILITARIOS
│   │   ├── 📄 RelayCommand.cs            ← Comando para MVVM
│   │   └── 📄 ViewModelBase.cs           ← Base para ViewModels
│   │
│   ├── 📄 App.xaml                       ← Configuración global de app
│   ├── 📄 App.xaml.cs                    ← Inyección de dependencias
│   │
│   └── 📂 Properties/
│       └── 📄 launchSettings.json        ← Configuración de ejecución
│
├── 🔵 .vscode/                           ← CONFIGURACIÓN VS CODE
│   ├── 📄 launch.json                    ← Debug configuration
│   ├── 📄 tasks.json                     ← Tareas (build, run)
│   └── 📄 extensions.json                ← Extensiones recomendadas
│
├── 🔵 .github/                           ← CONFIG GITHUB
│   └── 📄 copilot-instructions.md        ← Instrucciones de Copilot
│
├── 📄 .gitignore                         ← Archivos a ignorar en Git
└── 📄 .editorconfig                      ← Configuración de editor
```

## 🚀 Cómo Empezar

### 1️⃣ **LEER DOCUMENTACIÓN** (10 min)
```
Orden recomendado:
1. README.md              ← Visión general
2. QUICKSTART.md          ← Instalación y ejecución
3. ARCHITECTURE.md        ← Estructura del código
4. INTEGRATION_GUIDE.md   ← Integración con Whisper
```

### 2️⃣ **INSTALAR** (5 min)
```bash
# Python + Whisper
pip install -r requirements.txt

# .NET SDK (desde el navegador)
# https://dotnet.microsoft.com/download
```

### 3️⃣ **EJECUTAR** (1 min)
```bash
# Visual Studio
dotnet run --project SubtitleGenerator/

# O desde VS Code: F5
```

### 4️⃣ **USAR** (∞)
- Abre la app
- Selecciona micrófono
- Presiona "Iniciar Subtítulos"
- ¡Genera subtítulos en tiempo real!

## 📚 Guías por Tema

### 🎨 Cambiar UI
- **Ver**: [Views/SettingsWindow.xaml](SubtitleGenerator/Views/SettingsWindow.xaml)
- **Leer**: [ARCHITECTURE.md - ViewModels](ARCHITECTURE.md)
- **Editar**: TextBlock, Button, ComboBox en XAML + binding en ViewModel

### 🔊 Captura de Audio
- **Ver**: [AudioCaptureService.cs](SubtitleGenerator/Services/AudioCaptureService.cs)
- **Leer**: [INTEGRATION_GUIDE.md - Audio en Tiempo Real](INTEGRATION_GUIDE.md)
- **Ampliar**: Agregar captura de sistema (WASAPI)

### 🗣️ Transcripción Whisper
- **Ver**: [SpeechToTextService.cs](SubtitleGenerator/Services/SpeechToTextService.cs)
- **Leer**: [INTEGRATION_GUIDE.md - Whisper Integration](INTEGRATION_GUIDE.md)
- **Script**: [whisper_wrapper.py](whisper_wrapper.py)

### 🌐 Traducción
- **Ver**: [TranslationService.cs](SubtitleGenerator/Services/TranslationService.cs)
- **Leer**: [INTEGRATION_GUIDE.md - Traducción Real](INTEGRATION_GUIDE.md)
- **Ampliar**: Integrar API de traducción

### 🤖 Detección de Idioma
- **Ver**: [LanguageDetectionService.cs](SubtitleGenerator/Services/LanguageDetectionService.cs)
- **Leer**: [INTEGRATION_GUIDE.md - Language Detection](INTEGRATION_GUIDE.md)
- **Ampiliar**: Usar modelo ML local

### 🎯 MVVM Pattern
- **Ver**: [SettingsViewModel.cs](SubtitleGenerator/ViewModels/SettingsViewModel.cs)
- **Leer**: [ARCHITECTURE.md - MVVM Pattern](ARCHITECTURE.md)
- **Entender**: ViewModelBase.cs + RelayCommand.cs

## 🔄 Flujo de Desarrollo

```mermaid
graph TD
    A["👤 Usuario"] -->|Presiona Iniciar| B["SettingsViewModel"]
    B -->|Inicia captura| C["AudioCaptureService"]
    C -->|Audio capturado| D["SpeechToTextService"]
    D -->|Ejecuta Whisper| E["whisper_wrapper.py"]
    E -->|Retorna JSON| D
    D -->|TranscriptionResult| F["SubtitleOverlayViewModel"]
    F -->|¿Traducir?| G{"Modo"}
    G -->|Sí| H["TranslationService"]
    H -->|Texto traduc| I["SubtitleOverlay"]
    G -->|No| I
    I -->|INotifyPropertyChanged| J["SubtitleOverlayWindow XAML"]
    J -->|Data Binding| K["📺 Usuario ve subtítulo"]
```

## 📦 Paquetes NuGet Utilizados

| Paquete | Versión | Uso |
|---------|---------|-----|
| NAudio | 2.2.1 | Captura de audio |
| Microsoft.Extensions.DependencyInjection | 8.0.0 | Inyección de dependencias |
| Microsoft.Extensions.Logging | 8.0.0 | Logging |
| Microsoft.Extensions.Configuration | 8.0.0 | Configuración |
| CommunityToolkit.Mvvm | 8.2.2 | MVVM helpers |

## 🛠️ Herramientas Necesarias

| Herramienta | Versión | Uso |
|-------------|---------|-----|
| .NET SDK | 8.0+ | Compilar y ejecutar |
| Python | 3.8+ | Ejecutar Whisper |
| OpenAI Whisper | 20230314+ | Reconocimiento de voz |
| Visual Studio Code | Latest | Editor |
| Visual Studio | 2022+ | IDE (opcional) |

## 🔑 Conceptos Clave

### MVVM (Model-View-ViewModel)
- **Model**: `Models/Models.cs` - Datos puros
- **View**: `Views/*.xaml` - Interfaz
- **ViewModel**: `ViewModels/*.cs` - Lógica

### Servicios
- Lógica de negocio
- Interfaces para facilitar testing
- Inyección de dependencias
- Comunicación vía eventos

### Data Binding
- Automático entre View y ViewModel
- `INotifyPropertyChanged` notifica cambios
- Two-way binding en inputs

## ✨ Características Implementadas

✅ Captura de audio del micrófono con NAudio
✅ Transcripción con Whisper (local)
✅ Detección automática de idioma
✅ Traducción inglés ↔ español
✅ Ventana flotante (TopMost, draggable)
✅ Configuración editable en tiempo real
✅ Arquitectura limpia MVVM
✅ Inyección de dependencias
✅ Async/await en toda la app

## 🚧 Próximas Características (Roadmap)

⏳ **Phase 2:**
- [ ] Captura de audio del sistema (WASAPI)
- [ ] Historial de subtítulos
- [ ] Guardar transcripciones (.srt, .vtt)
- [ ] Atajos de teclado globales
- [ ] Temas personalizables

⏳ **Phase 3:**
- [ ] API REST para control remoto
- [ ] Sincronización con videos
- [ ] Modelos de traducción locales
- [ ] Base de datos de subtítulos
- [ ] Exportación a formatos multimedia

## 🐛 Troubleshooting

### Problema: "No se detecta micrófono"
→ Ver [QUICKSTART.md - Troubleshooting](QUICKSTART.md#troubleshooting-rápido)

### Problema: "Error de Whisper"
→ Instalar FFmpeg: `choco install ffmpeg`

### Problema: "Aplicación lenta"
→ Cambiar modelo: tiny → base → small

## 📖 Referencias

- [OpenAI Whisper GitHub](https://github.com/openai/whisper)
- [WPF Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [NAudio GitHub](https://github.com/naudio/NAudio)
- [MVVM Pattern](https://en.wikipedia.org/wiki/Model%E2%80%93view%E2%80%93viewmodel)
- [.NET 8 Docs](https://docs.microsoft.com/en-us/dotnet/)

## 👨‍💻 Cómo Contribuir

1. Fork del proyecto
2. Crea rama: `git checkout -b feature/mi-feature`
3. Commit: `git commit -am 'Add feature'`
4. Push: `git push origin feature/mi-feature`
5. Pull Request

## 📄 Licencia

MIT License - Código abierto para uso personal y comercial

## 💬 Soporte

¿Preguntas?
- Revisa la documentación
- Abre un issue en GitHub
- Checa los archivos .md en la raíz del proyecto

---

**Última actualización**: 18 de marzo de 2026

**Estado**: ✨ Producción Ready (Base)

**Mantenedor**: Generador de Subtítulos Contributors

¡Gracias por usar el Generador de Subtítulos! 🎉
