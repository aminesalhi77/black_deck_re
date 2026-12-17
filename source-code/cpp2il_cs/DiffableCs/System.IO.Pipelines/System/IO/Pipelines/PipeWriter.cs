namespace System.IO.Pipelines;

public abstract class PipeWriter : IBufferWriter<Byte>
{
	private PipeWriterStream _stream; //Field offset: 0x10

	protected PipeWriter() { }

	public abstract void Advance(int bytes) { }

	[NullableContext(1)]
	public override Stream AsStream(bool leaveOpen = false) { }

	[NullableContext(2)]
	public abstract void Complete(Exception exception = null) { }

	[NullableContext(2)]
	public override ValueTask CompleteAsync(Exception exception = null) { }

	public abstract ValueTask<FlushResult> FlushAsync(CancellationToken cancellationToken = null) { }

	public abstract Span<Byte> GetSpan(int sizeHint = 0) { }

	public override ValueTask<FlushResult> WriteAsync(ReadOnlyMemory<Byte> source, CancellationToken cancellationToken = null) { }

}

