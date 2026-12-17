namespace UnityEngine.Audio;

[ExcludeFromObjectFactory]
[ExcludeFromPreset]
[NativeHeader("Modules/Audio/Public/AudioMixer.h")]
[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioMixer.bindings.h")]
public class AudioMixer : object
{

	[NativeMethod]
	public bool GetFloat(string name, out float value) { }

	[NativeMethod]
	public bool SetFloat(string name, float value) { }

}

