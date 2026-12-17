namespace Spine;

public class PathConstraintMixTimeline : CurveTimeline
{
	private readonly int pathConstraintIndex; //Field offset: 0x28

	public virtual int FrameEntries
	{
		 get { } //Length: 8
	}

	public PathConstraintMixTimeline(int frameCount, int bezierCount, int pathConstraintIndex) { }

	[NullableContext(1)]
	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

	public virtual int get_FrameEntries() { }

	public void SetFrame(int frame, float time, float mixRotate, float mixX, float mixY) { }

}

