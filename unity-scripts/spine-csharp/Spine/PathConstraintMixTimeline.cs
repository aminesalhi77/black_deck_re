namespace Spine;

public class PathConstraintMixTimeline : CurveTimeline
{
	private readonly int pathConstraintIndex;

	public override int FrameEntries => 0;

	public PathConstraintMixTimeline(int frameCount, int bezierCount, int pathConstraintIndex)
		: base(0, 0, (string[])null)
	{
	}

	public void SetFrame(int frame, float time, float mixRotate, float mixX, float mixY)
	{
	}

	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction)
	{
	}
}
