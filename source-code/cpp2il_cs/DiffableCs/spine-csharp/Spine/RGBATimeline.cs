namespace Spine;

public class RGBATimeline : CurveTimeline
{
	private readonly int slotIndex; //Field offset: 0x28

	public virtual int FrameEntries
	{
		 get { } //Length: 8
	}

	public RGBATimeline(int frameCount, int bezierCount, int slotIndex) { }

	[NullableContext(1)]
	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

	public virtual int get_FrameEntries() { }

	public void SetFrame(int frame, float time, float r, float g, float b, float a) { }

}

