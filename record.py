import sounddevice as sd
from scipy.io.wavfile import write

fs = 44100
seconds = 5

print("🎤 Grabando...")
audio = sd.rec(int(seconds * fs), samplerate=fs, channels=1)
sd.wait()

write("test.wav", fs, audio)

print("✅ Audio guardado como test.wav")