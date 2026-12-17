namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class TrackEntry : IPoolable<TrackEntry>
{
	internal Animation animation; //Field offset: 0x10
	internal TrackEntry previous; //Field offset: 0x18
	internal TrackEntry next; //Field offset: 0x20
	internal TrackEntry mixingFrom; //Field offset: 0x28
	internal TrackEntry mixingTo; //Field offset: 0x30
	[CompilerGenerated]
	private TrackEntryDelegate Start; //Field offset: 0x38
	[CompilerGenerated]
	private TrackEntryDelegate Interrupt; //Field offset: 0x40
	[CompilerGenerated]
	private TrackEntryDelegate End; //Field offset: 0x48
	[CompilerGenerated]
	private TrackEntryDelegate Dispose; //Field offset: 0x50
	[CompilerGenerated]
	private TrackEntryDelegate Complete; //Field offset: 0x58
	[CompilerGenerated]
	private TrackEntryEventDelegate Event; //Field offset: 0x60
	internal int trackIndex; //Field offset: 0x68
	internal bool loop; //Field offset: 0x6C
	internal bool holdPrevious; //Field offset: 0x6D
	internal bool reverse; //Field offset: 0x6E
	internal bool shortestRotation; //Field offset: 0x6F
	internal float eventThreshold; //Field offset: 0x70
	internal float attachmentThreshold; //Field offset: 0x74
	internal float drawOrderThreshold; //Field offset: 0x78
	internal float animationStart; //Field offset: 0x7C
	internal float animationEnd; //Field offset: 0x80
	internal float animationLast; //Field offset: 0x84
	internal float nextAnimationLast; //Field offset: 0x88
	internal float delay; //Field offset: 0x8C
	internal float trackTime; //Field offset: 0x90
	internal float trackLast; //Field offset: 0x94
	internal float nextTrackLast; //Field offset: 0x98
	internal float trackEnd; //Field offset: 0x9C
	internal float timeScale; //Field offset: 0xA0
	internal float alpha; //Field offset: 0xA4
	internal float mixTime; //Field offset: 0xA8
	internal float mixDuration; //Field offset: 0xAC
	internal float interruptAlpha; //Field offset: 0xB0
	internal float totalAlpha; //Field offset: 0xB4
	internal MixBlend mixBlend; //Field offset: 0xB8
	internal readonly ExposedList<Int32> timelineMode; //Field offset: 0xC0
	internal readonly ExposedList<TrackEntry> timelineHoldMix; //Field offset: 0xC8
	internal readonly ExposedList<Single> timelinesRotation; //Field offset: 0xD0

	public event TrackEntryDelegate Complete
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public float Alpha
	{
		 get { } //Length: 8
	}

	public Animation Animation
	{
		 get { } //Length: 8
	}

	public float AnimationLast
	{
		 get { } //Length: 8
	}

	public float AnimationTime
	{
		 get { } //Length: 196
	}

	public float InterruptAlpha
	{
		 get { } //Length: 8
	}

	public bool Loop
	{
		 get { } //Length: 8
	}

	public float MixDuration
	{
		 get { } //Length: 8
	}

	public TrackEntry MixingFrom
	{
		 get { } //Length: 8
	}

	public float MixTime
	{
		 get { } //Length: 8
	}

	public TrackEntry() { }

	[CompilerGenerated]
	public void add_Complete(TrackEntryDelegate value) { }

	public float get_Alpha() { }

	public Animation get_Animation() { }

	public float get_AnimationLast() { }

	public float get_AnimationTime() { }

	public float get_InterruptAlpha() { }

	public bool get_Loop() { }

	public float get_MixDuration() { }

	public TrackEntry get_MixingFrom() { }

	public float get_MixTime() { }

	internal void OnComplete() { }

	internal void OnDispose() { }

	internal void OnEnd() { }

	internal void OnEvent(Event e) { }

	internal void OnInterrupt() { }

	internal void OnStart() { }

	[CompilerGenerated]
	public void remove_Complete(TrackEntryDelegate value) { }

	public override void Reset() { }

	public virtual string ToString() { }

}

