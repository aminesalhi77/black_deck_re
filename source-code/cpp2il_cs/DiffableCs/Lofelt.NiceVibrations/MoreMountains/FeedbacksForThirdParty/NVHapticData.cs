namespace MoreMountains.FeedbacksForThirdParty;

[Nullable(0)]
[NullableContext(1)]
public class NVHapticData
{
	public int SampleCount; //Field offset: 0x10
	public HapticClip Clip; //Field offset: 0x18
	public List<NVAmplitudePoint> AmplitudePoints; //Field offset: 0x20
	public List<NVFrequencyPoint> FrequencyPoints; //Field offset: 0x28
	public GamepadRumble RumbleData; //Field offset: 0x30

	public NVHapticData() { }

}

