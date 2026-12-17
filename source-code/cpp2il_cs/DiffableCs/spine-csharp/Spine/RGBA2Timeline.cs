namespace Spine;

public class RGBA2Timeline : CurveTimeline
{
	private readonly int slotIndex; //Field offset: 0x28

	public virtual int FrameEntries
	{
		 get { } //Length: 8
	}

	public RGBA2Timeline(int frameCount, int bezierCount, int slotIndex) { }

	[NullableContext(1)]
	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

	public virtual int get_FrameEntries() { }

	public void SetFrame(int frame, float time, float r, float g, float b, float a, float r2, float g2, float b2) { }

}

