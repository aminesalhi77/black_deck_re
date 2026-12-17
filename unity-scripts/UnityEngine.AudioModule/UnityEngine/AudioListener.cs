using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[StaticAccessor("AudioListenerBindings", StaticAccessorType.DoubleColon)]
[RequireComponent(typeof(Transform))]
public sealed class AudioListener : AudioBehaviour
{
	public static float volume
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[NativeProperty("ListenerPause")]
	public static bool pause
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

	[NativeThrows]
	private static void GetOutputDataHelper([Out] float[] samples, int channel)
	{
	}

	[NativeThrows]
	private static void GetSpectrumDataHelper([Out] float[] samples, int channel, FFTWindow window)
	{
	}

	[Obsolete("GetOutputData returning a float[] is deprecated, use GetOutputData and pass a pre allocated array instead.")]
	public static float[] GetOutputData(int numSamples, int channel)
	{
		return null;
	}

	public static void GetOutputData(float[] samples, int channel)
	{
	}

	[Obsolete("GetSpectrumData returning a float[] is deprecated, use GetSpectrumData and pass a pre allocated array instead.")]
	public static float[] GetSpectrumData(int numSamples, int channel, FFTWindow window)
	{
		return null;
	}

	public static void GetSpectrumData(float[] samples, int channel, FFTWindow window)
	{
	}
}
