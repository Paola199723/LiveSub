# 🚀 Guía de Inicio Rápido

## 5 Minutos para Ejecutar la Aplicación

### Paso 1: Requisitos Previos (2 min)

**Windows:**
- [.NET 8 SDK](https://dotnet.microsoft.com/download) - Descarga e instala
- [Python 3.8+](https://www.python.org/downloads/) - Instala con "Add Python to PATH"
- [Visual Studio Code](https://code.visualstudio.com/) (opcional, puedes usar Visual Studio)

**Verificar instalación:**
```bash
dotnet --version
python --version
```

### Paso 2: Instalar Dependencias Python (2 min)

Abre una terminal en la carpeta del proyecto:

```bash
pip install -r requirements.txt
```

O manualmente:
```bash
pip install openai-whisper pyaudio numpy
```

### Paso 3: Abrir el Proyecto (1 min)

**Opción A - Visual Studio Code:**
```bash
# En la carpeta del proyecto
code .
```

**Opción B - Visual Studio:**
```bash
# Doble-clic en SubtitleGenerator.sln
```

**Opción C - Terminal:**
```bash
dotnet build
```

### Paso 4: Ejecutar la Aplicación

**Desde VS Code:**
1. Presiona `F5` (Debug) o `Ctrl+F5` (Release)
2. Selecciona ".NET Core" como ambiente

**Desde Terminal:**
```bash
dotnet run --project SubtitleGenerator/
```

**Desde Visual Studio:**
1. Abre la solución
2. Presiona `F5`

### Paso 5: Usar la Aplicación

1. **Selecciona tu micrófono** en el dropdown "Dispositivo de Audio"
2. **Elige idioma**: Auto-detectar, Español, o Inglés
3. **Elige modo**: Mantener idioma o Traducir
4. **Ajusta velocidad** con el slider (500ms es bueno para empezar)
5. **Presiona "Iniciar Subtítulos"** ▶️

¡La ventana flotante debería aparecer en la esquina inferior derecha!

## Primeros Pasos con Whisper

### Descargar modelo Whisper (primera vez)

```bash
# Se descarga automáticamente (~140 MB)
# Esto sucede la primera vez que ejecutes la app
# Modelo "base" en: C:\Users\TuUsuario\.cache\whisper\
```

### Prueba manual de Whisper

```bash
# Di algo en tu micrófono y guarda como archivo WAV
# Luego:
whisper audio.wav --language es
```

## Troubleshooting Rápido

| Problema | Solución |
|----------|----------|
| "No se detecta micrófono" | Verifica conexión, ejecuta "Actualizar" en la app |
| Error de Python | Instala Python desde python.org, marca "Add to PATH" |
| Error de Whisper | `pip install --upgrade openai-whisper` |
| Puerto ocupado | Reinicia la aplicación |
| Audio lento | Reduce el intervalo, básicamente usa "Tiny" model |

## Próximos Pasos

### 1. Cambiar Modelo de Whisper
En [whisper_wrapper.py](whisper_wrapper.py#L25):
```python
model = whisper.load_model("tiny")  # Más rápido
# o
model = whisper.load_model("medium")  # Más preciso
```

### 2. Agregar traducción real
Reemplaza `TranslationService.cs` con una API real:
- LibreTranslate (local)
- MyMemory API (online, gratis)
- DeepL (pagado, premium)

### 3. Capturar audio del sistema
Ver [INTEGRATION_GUIDE.md](INTEGRATION_GUIDE.md#6-captura-de-audio-del-sistema-wasapi)

### 4. Agregar comando para guardar transcripciones
```csharp
// En SettingsViewModel.cs
public ICommand ExportTranscriptCommand { get; }
```

## Tips Útiles

💡 **Optimizar para velocidad:**
```
Configuración → Modelo: tiny
              → Intervalo: 1000ms
              → Dispositivo: Mejor micrófono
```

💡 **Optimizar para precisión:**
```
Configuración → Modelo: medium
              → Intervalo: 500ms
              → Ubicación: Lugar silencioso
```

💡 **Cambiar tamaño de ventana:**
- Arrasta los bordes desde configuración
- O arrastra la ventana flotante manualmente

💡 **Atajos de teclado (futuro):**
- `Win + Alt + S` para mostrar/ocultar
- `Win + Alt + T` para traducción activada/desactivada

## Estructura de Carpetas

```
generadorDesubtitulos/
├── SubtitleGenerator/              ← Proyecto principal
│   ├── Views/                       ← Ventanas WPF
│   ├── ViewModels/                  ← Lógica de presentación
│   ├── Services/                    ← Servicios de negocio
│   ├── Models/                      ← Modelos de datos
│   ├── Utilities/                   ← Helpers
│   ├── App.xaml                     ← Configuración global
│   └── SubtitleGenerator.csproj     ← Definición del proyecto
│
├── whisper_wrapper.py               ← Script Python para Whisper
├── requirements.txt                 ← Dependencias Python
├── SubtitleGenerator.sln            ← Solución Visual Studio
├── README.md                        ← Documentación completa
├── ARCHITECTURE.md                  ← Guía de arquitectura
├── INTEGRATION_GUIDE.md             ← Guía de integración
└── QUICKSTART.md                    ← Este archivo

```

## Recursos

- 📖 [Documentación de Whisper](https://github.com/openai/whisper)
- 🎯 [MVVM en WPF](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/get-started/wpf-mvvm-overview)
- 🔧 [NAudio Tutorial](https://github.com/naudio/NAudio)
- 💪 [Modelos de traducción local](https://github.com/UKPLab/sentence-transformers)

## Problemas Frecuentes

### "ModuleNotFoundError: No module named 'whisper'"

```bash
pip install --upgrade openai-whisper
# o si tienes conda
conda install -c conda-forge openai-whisper
```

### "FileNotFoundError: The specified module could not be found"

Windows necesita C++ Redistributable:
- Descarga desde: https://support.microsoft.com/en-us/help/2977003/

### "OSError: [Errno 2] No such file or directory: 'ffmpeg'"

Whisper necesita FFmpeg:
```bash
# Windows con Chocolatey
choco install ffmpeg

# O descarga manualmente
# https://ffmpeg.org/download.html
```

## ¿Necesitas Ayuda?

1. Revisa [ARCHITECTURE.md](ARCHITECTURE.md) para entender el código
2. Mira [INTEGRATION_GUIDE.md](INTEGRATION_GUIDE.md) para integrar nuevos servicios
3. Abre un Issue con detalles del problema

---

**¡Listo! Ya estás generando subtítulos en tiempo real! 🎉**
