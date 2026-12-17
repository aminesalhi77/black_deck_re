using System.Buffers;

namespace System.IO.Pipelines;

public readonly struct ReadResult(ReadOnlySequence<byte> buffer, bool isCanceled, bool isCompleted)
{
	internal readonly ReadOnlySequence<byte> _resultBuffer = default;

	internal readonly ResultFlags _resultFlags = ResultFlags.None;

	public ReadOnlySequence<byte> Buffer => default;

	public bool IsCanceled => false;

	public bool IsCompleted => false;
}
