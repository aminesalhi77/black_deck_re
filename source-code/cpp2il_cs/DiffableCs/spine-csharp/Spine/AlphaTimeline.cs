namespace Spine;

public class AlphaTimeline : CurveTimeline1
{
	private readonly int slotIndex; //Field offset: 0x28

	public AlphaTimeline(int frameCount, int bezierCount, int slotIndex) { }

	[NullableContext(1)]
	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

}

