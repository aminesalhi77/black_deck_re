namespace Spine;

public class RGBATimeline : CurveTimeline
{
	private readonly int slotIndex;

	public override int FrameEntries => 0;

	public RGBATimeline(int frameCount, int bezierCount, int slotIndex)
		: base(0, 0, (string[])null)
	{
	}

	public void SetFrame(int frame, float time, float r, float g, float b, float a)
	{
	}

	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction)
	{
	}
}
