using System;
using System.Runtime.InteropServices;
using UnityEngine.Audio;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine;

[StaticAccessor("AudioSourceBindings", StaticAccessorType.DoubleColon)]
[RequireComponent(typeof(Transform))]
public sealed class AudioSource : AudioBehaviour
{
	public float volume
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float pitch
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[NativeProperty("SecPosition")]
	public float time
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[NativeProperty("SamplePosition")]
	public int timeSamples
	{
		[NativeMethod(IsThreadSafe = true)]
		get
		{
			return 0;
		}
		[NativeMethod(IsThreadSafe = true)]
		set
		{
		}
	}

	[NativeProperty("AudioClip")]
	public AudioClip clip
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AudioMixerGroup outputAudioMixerGroup
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool isPlaying
	{
		[NativeName("IsPlayingScripting")]
		get
		{
			return false;
		}
	}

	public bool isVirtual
	{
		[NativeName("GetLastVirtualState")]
		get
		{
			return false;
		}
	}

	public bool loop
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ignoreListenerVolume
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool playOnAwake
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ignoreListenerPause
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public AudioVelocityUpdateMode velocityUpdateMode
	{
		get
		{
			return AudioVelocityUpdateMode.Auto;
		}
		set
		{
		}
	}

	[NativeProperty("StereoPan")]
	public float panStereo
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[NativeProperty("SpatialBlendMix")]
	public float spatialBlend
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool spatialize
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool spatializePostEffects
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float reverbZoneMix
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool bypassEffects
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool bypassListenerEffects
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool bypassReverbZones
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float dopplerLevel
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float spread
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int priority
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool mute
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float minDistance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float maxDistance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public AudioRolloffMode rolloffMode
	{
		get
		{
			return AudioRolloffMode.Logarithmic;
		}
		set
		{
		}
	}

	[Obsolete("minVolume is not supported anymore. Use min-, maxDistance and rolloffMode instead.", true)]
	public float minVolume
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("maxVolume is not supported anymore. Use min-, maxDistance and rolloffMode instead.", true)]
	public float maxVolume
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("rolloffFactor is not supported anymore. Use min-, maxDistance and rolloffMode instead.", true)]
	public float rolloffFactor
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private static float GetPitch([NotNull("ArgumentNullException")] AudioSource source)
	{
		return 0f;
	}

	private static void SetPitch([NotNull("ArgumentNullException")] AudioSource source, float pitch)
	{
	}

	private static void PlayHelper([NotNull("ArgumentNullException")] AudioSource source, ulong delay)
	{
	}

	private void Play(double delay)
	{
	}

	private static void PlayOneShotHelper([NotNull("ArgumentNullException")] AudioSource source, [NotNull("NullExceptionObject")] AudioClip clip, float volumeScale)
	{
	}

	private void Stop(bool stopOneShots)
	{
	}

	[NativeThrows]
	private static void SetCustomCurveHelper([NotNull("ArgumentNullException")] AudioSource source, AudioSourceCurveType type, AnimationCurve curve)
	{
	}

	private static AnimationCurve GetCustomCurveHelper([NotNull("ArgumentNullException")] AudioSource source, AudioSourceCurveType type)
	{
		return null;
	}

	private static void GetOutputDataHelper([NotNull("ArgumentNullException")] AudioSource source, [Out] float[] samples, int channel)
	{
	}

	[NativeThrows]
	private static void GetSpectrumDataHelper([NotNull("ArgumentNullException")] AudioSource source, [Out] float[] samples, int channel, FFTWindow window)
	{
	}

	[ExcludeFromDocs]
	public void Play()
	{
	}

	public void Play([DefaultValue("0")] ulong delay)
	{
	}

	public void PlayDelayed(float delay)
	{
	}

	public void PlayScheduled(double time)
	{
	}

	[ExcludeFromDocs]
	public void PlayOneShot(AudioClip clip)
	{
	}

	public void PlayOneShot(AudioClip clip, [DefaultValue("1.0F")] float volumeScale)
	{
	}

	public void SetScheduledStartTime(double time)
	{
	}

	public void SetScheduledEndTime(double time)
	{
	}

	public void Stop()
	{
	}

	public void Pause()
	{
	}

	public void UnPause()
	{
	}

	[ExcludeFromDocs]
	public static void PlayClipAtPoint(AudioClip clip, Vector3 position)
	{
	}

	public static void PlayClipAtPoint(AudioClip clip, Vector3 position, [DefaultValue("1.0F")] float volume)
	{
	}

	public void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve)
	{
	}

	public AnimationCurve GetCustomCurve(AudioSourceCurveType type)
	{
		return null;
	}

	[Obsolete("GetOutputData returning a float[] is deprecated, use GetOutputData and pass a pre allocated array instead.")]
	public float[] GetOutputData(int numSamples, int channel)
	{
		return null;
	}

	public void GetOutputData(float[] samples, int channel)
	{
	}

	[Obsolete("GetSpectrumData returning a float[] is deprecated, use GetSpectrumData and pass a pre allocated array instead.")]
	public float[] GetSpectrumData(int numSamples, int channel, FFTWindow window)
	{
		return null;
	}

	public void GetSpectrumData(float[] samples, int channel, FFTWindow window)
	{
	}

	public bool SetSpatializerFloat(int index, float value)
	{
		return false;
	}

	public bool GetSpatializerFloat(int index, out float value)
	{
		value = default;
		return false;
	}

	public bool GetAmbisonicDecoderFloat(int index, out float value)
	{
		value = default;
		return false;
	}

	public bool SetAmbisonicDecoderFloat(int index, float value)
	{
		return false;
	}
}
