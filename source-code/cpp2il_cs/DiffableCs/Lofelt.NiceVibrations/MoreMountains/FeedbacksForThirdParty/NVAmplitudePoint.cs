namespace MoreMountains.FeedbacksForThirdParty;

public class NVAmplitudePoint
{
	public float time; //Field offset: 0x10
	public float amplitude; //Field offset: 0x14
	[Nullable(1)]
	public NVEmphasis emphasis; //Field offset: 0x18

	public NVAmplitudePoint() { }

}

