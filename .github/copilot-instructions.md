<!-- Instrucciones personalizadas para development del Generador de Subtítulos -->

# Generador de Subtítulos con WPF

## Contexto del Proyecto

Este proyecto es una aplicación de escritorio C# WPF para generar subtítulos en tiempo real desde audio de micrófono/sistema usando OpenAI Whisper localmente.

### Stack Tecnológico
- **Framework**: .NET 8, WPF
- **Patrón**: MVVM (Model-View-ViewModel)
- **Audio**: NAudio
- **Reconocimiento de voz**: OpenAI Whisper (Python)
- **DI**: Microsoft.Extensions.DependencyInjection

## Estructura del Proyecto

```
SubtitleGenerator/
├── Views/          → Ventanas XAML (WPF)
├── ViewModels/     → Lógica de presentación
├── Services/       → Lógica de negocio (Audio, Transcripción, Traducción)
├── Models/         → Modelos de datos
├── Utilities/      → RelayCommand, ViewModelBase
└── App.xaml/cs     → Configuración e inyección de dependencias
```

## Patrones y Convenciones

### Naming Convention
- **Servicios**: `I*Service` (interfaz) + `*Service` (implementación)
- **ViewModels**: `*ViewModel`
- **Windows**: `*Window`
- **Models**: Clases sin sufijo especial
- **Eventos**: Nombres descriptivos (e.g., `TranscriptionCompleted`)

### MVVM Rules
1. **Views** (.xaml): Solo UI, bindings a ViewModels
2. **ViewModels**: Hereda de `ViewModelBase`, implementa `INotifyPropertyChanged`
3. **Models**: Clases POCO, sin lógica de negocio
4. **Services**: Inyectados en ViewModels, implementan interfaces

### Async Pattern
- Usar `async Task` para operaciones sin retorno
- Usar `async Task<T>` para con retorno
- Siempre usar `await` en lugar de `.Result` o `.Wait()`
- Servicios exponen `async` methods

## Características Principales

1. **Captura de Audio**: Micrófono (16kHz, mono, 16-bit WAV)
2. **Transcripción**: Whisper ejecutado como proceso Python
3. **Detección de Idioma**: Heurística simple (es/en)
4. **Traducción**: Mock (implementar integraciones)
5. **UI**: Ventana flotante (TopMost, draggable) + configuración

## Próximas Mejoras

- [ ] Integrar LibreTranslate para traducción real
- [ ] Captura de audio del sistema (WASAPI)
- [ ] Historial de transcripciones
- [ ] Atajos de teclado globales
- [ ] Testing unitario
- [ ] Logger structurado

## Archivos Importantes

| Archivo | Propósito |
|---------|-----------|
| `App.xaml.cs` | Inyección de dependencias |
| `Views/SettingsWindow.xaml` | UI configuración |
| `Views/SubtitleOverlayWindow.xaml` | Ventana flotante |
| `Services/AudioCaptureService.cs` | Captura de audio |
| `Services/SpeechToTextService.cs` | Transcripción |
| `ARCHITECTURE.md` | Guía de arquitectura |
| `INTEGRATION_GUIDE.md` | Integración Whisper |
| `whisper_wrapper.py` | Script Python Whisper |

## Reglas de Desarrollo

✅ **Haz:**
- Usar interfaces para todos los servicios
- Mantener ViewModels sin código de UI
- Usar async/await correctamente
- Documentar cambios en ARCHITECTURE.md
- Testear cambios manualmente

❌ **Evita:**
- Code-behind con lógica de negocio
- Servicios acoplados
- Operaciones sincrónicas largas
- Propiedades sin bindings en MVVM
- Cambios sin documentar

## Comandos Útiles

```bash
# Compilar
dotnet build SubtitleGenerator/

# Ejecutar
dotnet run --project SubtitleGenerator/

# Debug (VS Code)
F5 o Ctrl+F5

# Limpiar
dotnet clean SubtitleGenerator/
```

## Stack Technologies to Remember

- **Binding**: `{Binding PropertyName}`, `{Binding PropertyName, StringFormat={}texto: {0}}`
- **Commands**: `{Binding CommandName}` + `RelayCommand<T>`
- **Events**: Eventos de servicio a ViewModel (IObserver pattern)
- **Async**: `await Dispatcher.InvokeAsync(async () => {...})`

## Preguntas Frecuentes de Dev

**P: ¿Cómo agregar un nuevo servicio?**
R: 1) Crear interfaz en `Services/ServiceInterfaces.cs`, 2) Implementar en `Services/`, 3) Registrar en `App.xaml.cs`

**P: ¿Cómo conectar UI a lógica?**
R: Usar binding en XAML: `{Binding PropertyName}` conecta a ViewModel

**P: ¿Cómo manejar eventos?**
R: Servicios disparan eventos, ViewModels se suscriben: `service.EventName += ViewModel_EventName;`

**P: ¿Cómo traducir entre idiomas?**
R: Ampliar `TranslationService` con API real (LibreTranslate, MyMemory, etc)

---

**Última actualización**: 18 de marzo de 2026
