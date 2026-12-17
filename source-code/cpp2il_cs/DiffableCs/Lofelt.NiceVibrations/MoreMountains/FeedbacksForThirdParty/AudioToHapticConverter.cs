namespace MoreMountains.FeedbacksForThirdParty;

[Nullable(0)]
[NullableContext(1)]
public class AudioToHapticConverter
{

	public AudioToHapticConverter() { }

	protected static GamepadRumble ConvertRumbleData(NVHapticData data, int totalDurationMs, bool normalizeAmplitude = false, float normalizeAmplitudeFactor = 1, bool normalizeFrequency = false, float normalizeFrequencyFactor = 1) { }

	protected static float EstimateFrequencyZCR(Single[] frame, int sampleRate) { }

	public static NVHapticData GenerateHapticFile(AudioClip audioClip, string outputFolder, string outputFileName, bool normalizeAmplitude = false, float normalizeAmplitudeFactor = 1, bool normalizeFrequency = false, float normalizeFrequencyFactor = 1, int sampleCount = 100) { }

	protected static Single[] Normalize(Single[] data, float maxDesiredValue) { }

}

