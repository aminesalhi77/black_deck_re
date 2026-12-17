namespace System.IO.Pipelines;

public struct FlushResult(bool isCanceled, bool isCompleted)
{
	internal ResultFlags _resultFlags = ResultFlags.None;

	public bool IsCanceled => false;

	public bool IsCompleted => false;
}
