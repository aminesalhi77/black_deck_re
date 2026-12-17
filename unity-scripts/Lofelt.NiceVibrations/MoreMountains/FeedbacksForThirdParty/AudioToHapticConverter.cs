using Lofelt.NiceVibrations;
using UnityEngine;

namespace MoreMountains.FeedbacksForThirdParty;

public class AudioToHapticConverter
{
	public static NVHapticData GenerateHapticFile(AudioClip audioClip, string outputFolder, string outputFileName, bool normalizeAmplitude = false, float normalizeAmplitudeFactor = 1f, bool normalizeFrequency = false, float normalizeFrequencyFactor = 1f, int sampleCount = 100)
	{
		return null;
	}

	protected static GamepadRumble ConvertRumbleData(NVHapticData data, int totalDurationMs, bool normalizeAmplitude = false, float normalizeAmplitudeFactor = 1f, bool normalizeFrequency = false, float normalizeFrequencyFactor = 1f)
	{
		return default;
	}

	protected static float[] Normalize(float[] data, float maxDesiredValue)
	{
		return null;
	}

	protected static float EstimateFrequencyZCR(float[] frame, int sampleRate)
	{
		return 0f;
	}
}
