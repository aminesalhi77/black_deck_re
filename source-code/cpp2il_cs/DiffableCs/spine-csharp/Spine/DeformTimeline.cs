namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class DeformTimeline : CurveTimeline
{
	private readonly int slotIndex; //Field offset: 0x28
	private readonly VertexAttachment attachment; //Field offset: 0x30
	internal Single[][] vertices; //Field offset: 0x38

	public DeformTimeline(int frameCount, int bezierCount, int slotIndex, VertexAttachment attachment) { }

	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

	private float GetCurvePercent(float time, int frame) { }

	public void SetFrame(int frame, float time, Single[] vertices) { }

}

