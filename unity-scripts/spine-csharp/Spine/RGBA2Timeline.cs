namespace Spine;

public class RGBA2Timeline : CurveTimeline
{
	private readonly int slotIndex;

	public override int FrameEntries => 0;

	public RGBA2Timeline(int frameCount, int bezierCount, int slotIndex)
		: base(0, 0, (string[])null)
	{
	}

	public void SetFrame(int frame, float time, float r, float g, float b, float a, float r2, float g2, float b2)
	{
	}

	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction)
	{
	}
}
