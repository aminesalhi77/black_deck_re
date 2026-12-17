using System.Runtime.CompilerServices;

namespace Spine;

public class TrackEntry : Pool<TrackEntry>.IPoolable
{
	internal Animation animation;

	internal TrackEntry previous;

	internal TrackEntry next;

	internal TrackEntry mixingFrom;

	internal TrackEntry mixingTo;

	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Start;

	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Interrupt;

	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate End;

	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate Dispose;

	[CompilerGenerated]
	private AnimationState.TrackEntryDelegate m_Complete;

	[CompilerGenerated]
	private AnimationState.TrackEntryEventDelegate Event;

	internal int trackIndex;

	internal bool loop;

	internal bool holdPrevious;

	internal bool reverse;

	internal bool shortestRotation;

	internal float eventThreshold;

	internal float attachmentThreshold;

	internal float drawOrderThreshold;

	internal float animationStart;

	internal float animationEnd;

	internal float animationLast;

	internal float nextAnimationLast;

	internal float delay;

	internal float trackTime;

	internal float trackLast;

	internal float nextTrackLast;

	internal float trackEnd;

	internal float timeScale;

	internal float alpha;

	internal float mixTime;

	internal float mixDuration;

	internal float interruptAlpha;

	internal float totalAlpha;

	internal MixBlend mixBlend;

	internal readonly ExposedList<int> timelineMode;

	internal readonly ExposedList<TrackEntry> timelineHoldMix;

	internal readonly ExposedList<float> timelinesRotation;

	public Animation Animation => null;

	public bool Loop => false;

	public float AnimationLast => 0f;

	public float AnimationTime => 0f;

	public float Alpha => 0f;

	public float InterruptAlpha => 0f;

	public float MixTime => 0f;

	public float MixDuration => 0f;

	public TrackEntry MixingFrom => null;

	public event AnimationState.TrackEntryDelegate Complete
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	internal void OnStart()
	{
	}

	internal void OnInterrupt()
	{
	}

	internal void OnEnd()
	{
	}

	internal void OnDispose()
	{
	}

	internal void OnComplete()
	{
	}

	internal void OnEvent(Event e)
	{
	}

	public void Reset()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
