using System;

namespace BlackDeck.UI;

public class UITimerAction
{
	public Action Action { get; }

	public float Delay { get; }

	public bool RealTime { get; }

	public float StartTime { get; }

	public UITimerAction(Action action, float delay, bool realTime = false)
	{
	}
}
