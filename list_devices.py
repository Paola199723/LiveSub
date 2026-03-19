import sounddevice as sd
import json

def list_audio_devices():
    devices = sd.query_devices()
    device_list = []

    for i, device in enumerate(devices):
        device_info = {
            "id": i,
            "name": device['name'],
            "input": device['max_input_channels'],
            "output": device['max_output_channels']
        }
        device_list.append(device_info)

    return device_list

if __name__ == "__main__":
    devices = list_audio_devices()
    print(json.dumps(devices, indent=2))