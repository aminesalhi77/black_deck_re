namespace System.IO.Pipelines;

[DebuggerDisplay("State = {_state}")]
internal struct PipeOperationState
{
	[Flags]
	public enum State
	{
		Reading = 1,
		ReadingTentative = 2,
		Writing = 4,
	}

	private State _state; //Field offset: 0x0

	public bool IsReadingActive
	{
		 get { } //Length: 12
	}

	public bool IsWritingActive
	{
		 get { } //Length: 12
	}

	public void BeginRead() { }

	public void BeginReadTentative() { }

	public void BeginWrite() { }

	public void EndRead() { }

	public void EndWrite() { }

	public bool get_IsReadingActive() { }

	public bool get_IsWritingActive() { }

}

