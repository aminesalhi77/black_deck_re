namespace Spine;

public class DeformTimeline : CurveTimeline
{
	private readonly int slotIndex;

	private readonly VertexAttachment attachment;

	internal float[][] vertices;

	public DeformTimeline(int frameCount, int bezierCount, int slotIndex, VertexAttachment attachment)
		: base(0, 0, (string[])null)
	{
	}

	public void SetFrame(int frame, float time, float[] vertices)
	{
	}

	private float GetCurvePercent(float time, int frame)
	{
		return 0f;
	}

	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction)
	{
	}
}
