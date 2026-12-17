namespace Spine;

public class PathConstraintSpacingTimeline : CurveTimeline1
{
	private readonly int pathConstraintIndex; //Field offset: 0x28

	public PathConstraintSpacingTimeline(int frameCount, int bezierCount, int pathConstraintIndex) { }

	[NullableContext(1)]
	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixBlend blend, MixDirection direction) { }

}

