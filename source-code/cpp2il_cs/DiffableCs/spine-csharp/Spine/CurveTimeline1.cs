namespace Spine;

public abstract class CurveTimeline1 : CurveTimeline
{

	public virtual int FrameEntries
	{
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public CurveTimeline1(int frameCount, int bezierCount, string propertyId) { }

	public virtual int get_FrameEntries() { }

	public float GetCurveValue(float time) { }

	public void SetFrame(int frame, float time, float value) { }

}

