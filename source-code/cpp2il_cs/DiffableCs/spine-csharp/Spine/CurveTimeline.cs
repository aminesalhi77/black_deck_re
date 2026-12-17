namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public abstract class CurveTimeline : Timeline
{
	internal Single[] curves; //Field offset: 0x20

	public CurveTimeline(int frameCount, int bezierCount, String[] propertyIds) { }

	public float GetBezierValue(float time, int frameIndex, int valueOffset, int i) { }

	public void SetBezier(int bezier, int frame, int value, float time1, float value1, float cx1, float cy1, float cx2, float cy2, float time2, float value2) { }

	public void SetStepped(int frame) { }

	public void Shrink(int bezierCount) { }

}

