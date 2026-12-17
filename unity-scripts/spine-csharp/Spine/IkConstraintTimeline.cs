namespace Spine;

public class IkConstraintTimeline : CurveTimeline
{
	private readonly int ikConstraintIndex;

	public override int FrameEntries => 0;

	public IkConstraintTimeline(int frameCount, int bezierCount, int ikConstraintIndex)
		: base(0, 0, (string[])null)
	{
	}

	public void SetFrame(int frame, float time, float mix, float softness, int bendDirection, bool compress, bool stretch)
	{
	}

	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction)
	{
	}
}
