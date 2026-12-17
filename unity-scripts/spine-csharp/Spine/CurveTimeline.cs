namespace Spine;

public abstract class CurveTimeline : Timeline
{
	internal float[] curves;

	public CurveTimeline(int frameCount, int bezierCount, params string[] propertyIds)
		: base(0, (string[])null)
	{
	}

	public void SetStepped(int frame)
	{
	}

	public void Shrink(int bezierCount)
	{
	}

	public void SetBezier(int bezier, int frame, int value, float time1, float value1, float cx1, float cy1, float cx2, float cy2, float time2, float value2)
	{
	}

	public float GetBezierValue(float time, int frameIndex, int valueOffset, int i)
	{
		return 0f;
	}
}
