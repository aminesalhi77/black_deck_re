namespace System.IO.Pipelines;

public struct FlushResult
{
	internal ResultFlags _resultFlags; //Field offset: 0x0

	public bool IsCanceled
	{
		 get { } //Length: 12
	}

	public bool IsCompleted
	{
		 get { } //Length: 12
	}

	public FlushResult(bool isCanceled, bool isCompleted) { }

	public bool get_IsCanceled() { }

	public bool get_IsCompleted() { }

}

