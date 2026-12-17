namespace Spine;

public abstract class CurveTimeline2 : CurveTimeline
{

	public virtual int FrameEntries
	{
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public CurveTimeline2(int frameCount, int bezierCount, string propertyId1, string propertyId2) { }

	public virtual int get_FrameEntries() { }

	public void SetFrame(int frame, float time, float value1, float value2) { }

}

