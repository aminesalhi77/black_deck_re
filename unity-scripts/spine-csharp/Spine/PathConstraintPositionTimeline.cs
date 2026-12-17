namespace Spine;

public class PathConstraintPositionTimeline : CurveTimeline1
{
	private readonly int pathConstraintIndex;

	public PathConstraintPositionTimeline(int frameCount, int bezierCount, int pathConstraintIndex)
		: base(0, 0, null)
	{
	}

	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction)
	{
	}
}
