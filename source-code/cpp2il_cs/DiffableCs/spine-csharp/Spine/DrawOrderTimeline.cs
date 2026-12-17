namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class DrawOrderTimeline : Timeline
{
	private static readonly String[] propertyIds; //Field offset: 0x0
	private readonly Int32[][] drawOrders; //Field offset: 0x20

	private static DrawOrderTimeline() { }

	public DrawOrderTimeline(int frameCount) { }

	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

	public void SetFrame(int frame, float time, Int32[] drawOrder) { }

}

