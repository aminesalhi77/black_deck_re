namespace Spine;

public abstract class CurveTimeline1 : CurveTimeline
{
	public override int FrameEntries => 0;

	public CurveTimeline1(int frameCount, int bezierCount, string propertyId)
		: base(0, 0, (string[])null)
	{
	}

	public void SetFrame(int frame, float time, float value)
	{
	}

	public float GetCurveValue(float time)
	{
		return 0f;
	}
}
