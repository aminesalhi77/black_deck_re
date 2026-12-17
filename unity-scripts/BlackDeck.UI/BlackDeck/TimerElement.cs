using System;
using System.Runtime.CompilerServices;

namespace BlackDeck;

public class TimerElement
{
	[CompilerGenerated]
	private Action<TimeSpan> m_OnTick;

	[CompilerGenerated]
	private Action m_OnComplete;

	[CompilerGenerated]
	private Action<TimeSpan> m_OnStart;

	private TimeSpan _duration;

	private readonly ConfigEnums.ResourceType? _resourceType;

	private readonly TimersType? _timerType;

	private IFeatureTimer _featureTimer;

	public TimeSpan GetDuration => default;

	public bool IsTimerStarted { get; private set; }

	public event Action<TimeSpan> OnTick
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

	public event Action OnComplete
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

	public event Action<TimeSpan> OnStart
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

	public TimerElement(ConfigEnums.ResourceType resourceType, bool autoStart, Action<TimeSpan> start = null, Action<TimeSpan> tick = null, Action complete = null)
	{
	}

	public TimerElement(TimersType timerType, bool autoStart, Action<TimeSpan> start = null, Action<TimeSpan> tick = null, Action complete = null)
	{
	}

	public void StartTimer()
	{
	}

	private void TimerUpdatedHandler()
	{
	}

	private void TimerComplete()
	{
	}

	public void Reset()
	{
	}
}
