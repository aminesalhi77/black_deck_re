namespace System.Net;

internal struct InterlockedGate
{
	private int m_State;

	internal const int Open = 0;

	internal const int Triggering = 1;

	internal const int Triggered = 2;

	internal const int Signaling = 3;

	internal const int Signaled = 4;

	internal const int Completed = 5;

	internal void Reset()
	{
	}

	internal bool Trigger(bool exclusive)
	{
		return false;
	}

	internal bool StartTriggering(bool exclusive)
	{
		return false;
	}

	internal void FinishTriggering()
	{
	}

	internal bool StartSignaling(bool exclusive)
	{
		return false;
	}

	internal void FinishSignaling()
	{
	}

	internal bool Complete()
	{
		return false;
	}
}
