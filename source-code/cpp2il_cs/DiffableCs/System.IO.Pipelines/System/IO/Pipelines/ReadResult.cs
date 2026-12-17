namespace System.IO.Pipelines;

[IsReadOnly]
public struct ReadResult
{
	internal readonly ReadOnlySequence<Byte> _resultBuffer; //Field offset: 0x0
	internal readonly ResultFlags _resultFlags; //Field offset: 0x18

	public ReadOnlySequence<Byte> Buffer
	{
		 get { } //Length: 20
	}

	public bool IsCanceled
	{
		 get { } //Length: 12
	}

	public bool IsCompleted
	{
		 get { } //Length: 12
	}

	public ReadResult(ReadOnlySequence<Byte> buffer, bool isCanceled, bool isCompleted) { }

	public ReadOnlySequence<Byte> get_Buffer() { }

	public bool get_IsCanceled() { }

	public bool get_IsCompleted() { }

}

