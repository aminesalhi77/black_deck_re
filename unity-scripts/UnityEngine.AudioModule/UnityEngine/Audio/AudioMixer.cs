using UnityEngine.Bindings;

namespace UnityEngine.Audio;

[ExcludeFromPreset]
[NativeHeader("Modules/Audio/Public/AudioMixer.h")]
[ExcludeFromObjectFactory]
[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioMixer.bindings.h")]
public class AudioMixer : Object
{
	[NativeMethod]
	public bool SetFloat(string name, float value)
	{
		return false;
	}

	[NativeMethod]
	public bool GetFloat(string name, out float value)
	{
		value = default;
		return false;
	}
}
