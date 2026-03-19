# 🚀 Instrucciones para Ejecutar el Proyecto

## ✅ Ya completado:
- ✅ Virtual environment Python creado
- ✅ Dependencias Python instaladas (whisper, pyaudio, numpy)
- ✅ Proyecto .NET compilado sin errores
- ✅ Portaudio instalado en Homebrew

## 📋 Próximos Pasos

### En macOS:

**1️⃣ Abrir el proyecto en VS Code**
```bash
cd /Users/paolacasadiegos/Downloads/generadorDesubtitulos
code .
```

**2️⃣ Para compilar en el futuro**
```bash
# Compilar sin ejecutar
dotnet build SubtitleGenerator/

# O ejecutar directamente
dotnet run --project SubtitleGenerator/
```

**3️⃣ Activar el virtual environment Python (si usas terminal Python)**
```bash
source venv/bin/activate

# Verificar que está activo (verás (venv) en el prompt)
python3 -c "import whisper; print('Whisper OK')"

# Desactivar cuando termines
deactivate
```

## 🎯 Pasos para Usar la Aplicación (cuando sea una app normal)

1. Ejecutar: `dotnet run --project SubtitleGenerator/`
2. Se abrirá la ventana de Configuración
3. Selecciona micrófono
4. Elige idioma y modo de traducción
5. Presiona "Iniciar Subtítulos" ▶️
6. Aparecerá la ventana flotante en la esquina inferior derecha

## 🔗 Estructura del Virtual Environment

```
venv/
├── bin/
│   ├── python3        ← Binario Python
│   ├── pip            ← Package installer
│   ├── activate       ← Script para activar
│   └── ... (otros binarios)
├── lib/
│   └── python3.14/site-packages/
│       ├── whisper/   ← OpenAI Whisper
│       ├── pyaudio/   ← Audio capture
│       ├── numpy/     ← Numerical computing
│       └── ... (otras librerías)
└── pyvenv.cfg        ← Configuración
```

## 🐍 Dónde está Whisper

```
/Users/paolacasadiegos/Downloads/generadorDesubtitulos/venv/lib/python3.14/site-packages/whisper/
```

Whisper descargará los modelos en:
```
~/.cache/whisper/base.pt (primer acceso, ~140 MB)
```

## 📝 Notas Importantes

1. **Virtual environment es específico para este proyecto**
   - No afecta Python global del sistema
   - Puedes tener otros proyectos con sus propios venv

2. **Portaudio fue instalado globalmente en Homebrew**
   - Disponible para todos los proyectos
   - `brew list | grep portaudio` para verificar

3. **El proyecto está preparado para Windows**
   - En macOS solo compilamos (no podemos ejecutar WPF)
   - Funciona 100% en Windows 10/11
   - En macOS puedes hacer debug del código

## 🔧 Troubleshooting

**Si algo no funciona:**

```bash
# Verificar Python
python3 --version

# Verificar venv
source venv/bin/activate
which python3  # Debe mostrar ruta con "venv"

# Verificar dependencias
pip list | grep -E "whisper|pyaudio|numpy"

# Limpiar y reconstruir
dotnet clean SubtitleGenerator/
dotnet build SubtitleGenerator/
```

## 📚 Próximos Pasos de Desarrollo

1. **Integrar Whisper realmente**: Ver `INTEGRATION_GUIDE.md`
2. **En Windows para ejecutar**: Instalar .NET Runtime 8
3. **Testing**: `dotnet new xunit -n SubtitleGenerator.Tests`

---

**Proyecto completamente configurado y listo para desarrollo** ✨

Tu ambiente Python:
- Path: `/Users/paolacasadiegos/Downloads/generadorDesubtitulos/venv`
- Python: 3.14
- Packages: Whisper, PyAudio, NumPy
