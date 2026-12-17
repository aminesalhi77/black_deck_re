using System.Buffers;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO.Pipelines;

public abstract class PipeWriter : IBufferWriter<byte>
{
	private PipeWriterStream _stream;

	public abstract void Complete(Exception? exception = null);

	public virtual ValueTask CompleteAsync(Exception? exception = null)
	{
		return default;
	}

	public abstract ValueTask<FlushResult> FlushAsync(CancellationToken cancellationToken = default(CancellationToken));

	public abstract void Advance(int bytes);

	public abstract Span<byte> GetSpan(int sizeHint = 0);

	public virtual Stream AsStream(bool leaveOpen = false)
	{
		return null;
	}

	public virtual ValueTask<FlushResult> WriteAsync(ReadOnlyMemory<byte> source, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}
}
