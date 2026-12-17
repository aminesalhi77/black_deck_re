namespace System.Net;

internal struct InterlockedGate
{
	internal const int Open = 0; //Field offset: 0x0
	internal const int Triggering = 1; //Field offset: 0x0
	internal const int Triggered = 2; //Field offset: 0x0
	internal const int Signaling = 3; //Field offset: 0x0
	internal const int Signaled = 4; //Field offset: 0x0
	internal const int Completed = 5; //Field offset: 0x0
	private int m_State; //Field offset: 0x0

	internal bool Complete() { }

	internal void FinishSignaling() { }

	internal void FinishTriggering() { }

	internal void Reset() { }

	internal bool StartSignaling(bool exclusive) { }

	internal bool StartTriggering(bool exclusive) { }

	internal bool Trigger(bool exclusive) { }

}

