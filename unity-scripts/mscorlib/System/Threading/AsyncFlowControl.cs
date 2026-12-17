namespace System.Threading;

public struct AsyncFlowControl : IDisposable
{
	private bool useEC;

	private ExecutionContext _ec;

	private Thread _thread;

	internal void Setup()
	{
	}

	public void Dispose()
	{
	}

	public void Undo()
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(AsyncFlowControl obj)
	{
		return false;
	}
}
