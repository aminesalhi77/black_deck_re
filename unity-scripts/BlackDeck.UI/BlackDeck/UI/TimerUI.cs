using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TimerUI : MonoBehaviour
{
	[SerializeField]
	private GameObject root;

	[SerializeField]
	[Space]
	protected ClockAnimation clockAnimation;

	[SerializeField]
	protected TextMeshProUGUI timerText;

	[CompilerGenerated]
	private Action<TimeSpan> m_OnRefreshTimer;

	protected TimerElement TimerElement;

	public TimeSpan Duration => default;

	public event Action<TimeSpan> OnRefreshTimer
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

	public virtual void StartTimer(ConfigEnums.ResourceType resourceType)
	{
	}

	public virtual void StartTimer(TimersType timerType)
	{
	}

	public virtual void StopTimer()
	{
	}

	protected virtual void OnTimerStart(TimeSpan value)
	{
	}

	protected virtual void OnTick(TimeSpan value)
	{
	}

	protected virtual void OnComplete()
	{
	}

	protected virtual void RefreshTimerText(TimeSpan value)
	{
	}

	public virtual void Show()
	{
	}

	public virtual void Hide()
	{
	}
}
