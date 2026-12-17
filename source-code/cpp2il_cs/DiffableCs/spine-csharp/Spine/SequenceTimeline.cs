namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class SequenceTimeline : Timeline
{
	private readonly int slotIndex; //Field offset: 0x20
	private readonly IHasTextureRegion attachment; //Field offset: 0x28

	public virtual int FrameEntries
	{
		 get { } //Length: 8
	}

	public SequenceTimeline(int frameCount, int slotIndex, Attachment attachment) { }

	public virtual void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

	public virtual int get_FrameEntries() { }

	public void SetFrame(int frame, float time, SequenceMode mode, int index, float delay) { }

}

