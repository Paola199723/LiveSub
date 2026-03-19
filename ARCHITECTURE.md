# Guía de Arquitectura

## Patrón MVVM en el Proyecto

### 1. Estructura General

```
Model ←→ ViewModel ←→ View
 (Data)  (Logic)    (UI)
```

### 2. Componentes

#### Models (`SubtitleGenerator/Models/`)
- Contienen datos puros sin lógica
- `Settings`: Configuración de la app
- `Subtitle`: Subtítulo individual
- `TranscriptionResult`: Resultado de transcripción
- `TranslationResult`: Resultado de traducción

#### ViewModels (`SubtitleGenerator/ViewModels/`)

**SettingsViewModel**
- Gestiona la lógica de la ventana de configuración
- Propiedades: `SelectedLanguage`, `SelectedMode`, `UpdateInterval`, etc.
- Comandos: `StartSubtitlesCommand`, `StopSubtitlesCommand`
- Se comunica con servicios para obtener dispositivos

**SubtitleOverlayViewModel**
- Gestiona la visualización de subtítulos en la ventana flotante
- Propiedades: `CurrentSubtitle`, `DetectedLanguage`
- Método `HandleTranscriptionAsync()` para procesar transcripciones
- Aplica traducción si es necesario

#### Views (`SubtitleGenerator/Views/`)

**SettingsWindow.xaml**
- UI para la configuración
- Binding MVVM a `SettingsViewModel`
- Controles: ComboBox, Slider, Button

**SubtitleOverlayWindow.xaml**
- Ventana flotante de subtítulos
- Binding a `SubtitleOverlayViewModel`
- Siempre visible (TopMost)
- Draggable

### 3. Flujo de Datos

```
Usuario interactúa con SettingsWindow
           ↓
SettingsViewModel recibe el comando
           ↓
ViewModel solicita servicio (AudioCaptureService)
           ↓
Servicio ejecuta tarea
           ↓
ViewModel notifica cambios (INotifyPropertyChanged)
           ↓
View se actualiza automáticamente (Data Binding)
```

### 4. Inyección de Dependencias

En `App.xaml.cs`:

```csharp
private void ConfigureServices(IServiceCollection services)
{
    // Registrar una vez (Singleton) - comparte instancia
    services.AddSingleton<IAudioCaptureService, AudioCaptureService>();
    
    // Registrar múltiples (Transient) - nueva instancia cada vez
    services.AddTransient<SubtitleOverlayWindow>();
    
    // ViewModels normalmente Singleton para view única
    services.AddSingleton<SettingsViewModel>();
}
```

### 5. Propiedades con Data Binding

**Implementación en ViewModelBase:**

```csharp
private string _statusMessage = "Listo";

public string StatusMessage
{
    get => _statusMessage;
    set => SetProperty(ref _statusMessage, value);
}
```

**Uso en XAML:**

```xml
<TextBlock Text="{Binding StatusMessage}" />
```

Cuando `StatusMessage` cambia, el TextBlock se actualiza automáticamente.

### 6. Comandos (Relay Commands)

**Definición:**

```csharp
public ICommand StartSubtitlesCommand { get; }

public SettingsViewModel()
{
    // Comando con parámetro y condición
    StartSubtitlesCommand = new RelayCommand(
        _ => StartSubtitles(),           // Acción
        _ => !IsCapturing                 // Condición (puede ejecutarse?)
    );
}
```

**Uso en XAML:**

```xml
<Button Command="{Binding StartSubtitlesCommand}"
        Content="Iniciar" />
```

## Servicios (Capas de Negocio)

### Interfaz de Servicio

```csharp
public interface IAudioCaptureService
{
    event EventHandler<AudioDataEventArgs>? AudioDataCaptured;
    Task StartCapturingAsync();
    Task StopCapturingAsync();
}
```

### Implementación de Servicio

```csharp
public class AudioCaptureService : IAudioCaptureService
{
    public event EventHandler<AudioDataEventArgs>? AudioDataCaptured;
    
    public async Task StartCapturingAsync()
    {
        // Implementar captura
        AudioDataCaptured?.Invoke(this, args);
    }
}
```

### Ventajas de esta estructura

1. **Testeable**: Puedes reemplazar con mocks
2. **Escalable**: Agregar servicios sin cambiar existing
3. **Mantenible**: Separación clara de responsabilidades
4. **Reutilizable**: Un servicio varios ViewModels

## Flujo de la Aplicación

```
1. INICIO
   ↓
2. App.xaml.cs
   - ConfigureServices() registra todas las dependencias
   - CreateServiceProvider() construye el contenedor
   ↓
3. SettingsWindow se muestra
   - SettingsViewModel inyectado
   - UI lista para interacción
   ↓
4. Usuario presiona "Iniciar Subtítulos"
   - Comando StartSubtitlesCommand se ejecuta
   - SettingsViewModel.StartSubtitles() llamado
   ↓
5. Se abre SubtitleOverlayWindow
   - SubtitleOverlayViewModel inicializado
   - AudioCaptureService inicia captura
   ↓
6. Audio capturado
   - AudioCaptureService dispara AudioDataCaptured
   - SpeechToTextService procesa audio
   ↓
7. Transcripción completada
   - SubtitleOverlayViewModel recibe TranscriptionResult
   - Traduce si es necesario
   - Actualiza CurrentSubtitle
   - UI se actualiza automáticamente
   ↓
8. Usuario cierra ventana flotante
   - SubtitlesStopRequested event
   - AudioCaptureService detiene captura
   ↓
9. FIN
```

## Extensión del Proyecto

### Agregar un nuevo ViewModel

1. Crear clase en `ViewModels/`
2. Heredar de `ViewModelBase`
3. Registrar en `App.xaml.cs`

```csharp
public class NewViewModel : ViewModelBase
{
    private string _myProperty = "inicial";
    
    public string MyProperty
    {
        get => _myProperty;
        set => SetProperty(ref _myProperty, value);
    }
}
```

### Agregar un nuevo Servicio

1. Crear interfaz en `Services/ServiceInterfaces.cs`
2. Crear implementación en `Services/`
3. Registrar en `App.xaml.cs`

```csharp
public interface INewService
{
    Task DoSomethingAsync();
}

public class NewService : INewService
{
    public async Task DoSomethingAsync()
    {
        // Implementación
    }
}
```

### Agregar una nueva Vista

1. Crear archivo XAML en `Views/`
2. Crear code-behind en `Views/`
3. Inyectar ViewModel en constructor
4. Registrar en `App.xaml.cs` si es necesario

```xml
<!-- NewWindow.xaml -->
<Window x:Class="SubtitleGenerator.Views.NewWindow"
        DataContext="{Binding}">
    <!-- XAML -->
</Window>
```

```csharp
// NewWindow.xaml.cs
public partial class NewWindow : Window
{
    public NewWindow(NewViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
```

## Patrones Usados

| Patrón | Uso |
|--------|-----|
| MVVM | Separación UI-Lógica |
| Dependency Injection | Gestión de dependencias |
| Observer (Events) | Comunicación entre servicios |
| Command Pattern | Acciones del usuario |
| Singleton/Transient | Ciclo de vida de objetos |

## Mejores Prácticas

✅ **Haz:**
- Usar async/await para operaciones largas
- Mantener ViewModels sin lógica de UI
- Usar interfaces para servicios
- Validar entrada de usuario

❌ **Evita:**
- Code-behind con lógica de negocio
- Servicios acoplados entre sí
- Propiedades sin setter en UI binding
- Operaciones síncronas largas en UI thread
