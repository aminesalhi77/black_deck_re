namespace Spine;

public class PathConstraintPositionTimeline : CurveTimeline1
{
	private readonly int pathConstraintIndex; //Field offset: 0x28

	public PathConstraintPositionTimeline(int frameCount, int bezierCount, int pathConstraintIndex) { }

	[NullableContext(1)]
	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

}

