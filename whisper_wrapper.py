#!/usr/bin/env python3
"""
Wrapper para integrar Whisper con la aplicación de C#
Este script actúa como intermediario para realizar la transcripción con Whisper

Requisitos previos:
    pip install openai-whisper pyaudio numpy

Uso desde C#:
    Ejecutar el proceso Python con argumentos de archivo de audio
"""

import sys
import json
import whisper
import os
from pathlib import Path

def transcribe_audio(audio_file_path: str, language: str = None) -> dict:
    """
    Transcribe un archivo de audio usando Whisper
    
    Args:
        audio_file_path: Ruta al archivo de audio
        language: Código de idioma ('es', 'en', etc.) o None para auto-detectar
    
    Returns:
        Diccionario con el resultado de la transcripción
    """
    try:
        # Cargar modelo (pequeño por defecto para rapidez)
        # Opciones: tiny, base, small, medium, large
        model = whisper.load_model("base", device="cpu")
        
        # Realizar transcripción
        result = model.transcribe(
            audio_file_path,
            language=language,
            verbose=False
        )
        
        return {
            "success": True,
            "text": result["text"],
            "language": result.get("language", "unknown"),
            "segments": result.get("segments", []),
            "error": None
        }
    
    except Exception as e:
        return {
            "success": False,
            "text": "",
            "language": "unknown",
            "segments": [],
            "error": str(e)
        }

def main():
    if len(sys.argv) < 2:
        print(json.dumps({
            "success": False,
            "error": "Uso: python whisper_wrapper.py <audio_file> [language]"
        }))
        sys.exit(1)
    
    audio_file = sys.argv[1]
    language = sys.argv[2] if len(sys.argv) > 2 else None
    
    # Validar que el archivo existe
    if not os.path.isfile(audio_file):
        print(json.dumps({
            "success": False,
            "error": f"El archivo de audio no existe: {audio_file}"
        }))
        sys.exit(1)
    
    # Realizar transcripción
    result = transcribe_audio(audio_file, language)
    
    # Enviar resultado en JSON a la aplicación C#
    print(json.dumps(result))

if __name__ == "__main__":
    main()
