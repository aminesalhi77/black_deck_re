namespace Spine;

public class IkConstraintTimeline : CurveTimeline
{
	private readonly int ikConstraintIndex; //Field offset: 0x28

	public virtual int FrameEntries
	{
		 get { } //Length: 8
	}

	public IkConstraintTimeline(int frameCount, int bezierCount, int ikConstraintIndex) { }

	[NullableContext(1)]
	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

	public virtual int get_FrameEntries() { }

	public void SetFrame(int frame, float time, float mix, float softness, int bendDirection, bool compress, bool stretch) { }

}

