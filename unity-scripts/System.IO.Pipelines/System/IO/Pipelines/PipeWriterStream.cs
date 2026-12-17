using System.Threading;
using System.Threading.Tasks;

namespace System.IO.Pipelines;

internal sealed class PipeWriterStream : Stream
{
	private readonly PipeWriter _pipeWriter;

	internal bool LeaveOpen { get; set; }

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => 0L;

	public override long Position
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public PipeWriterStream(PipeWriter pipeWriter, bool leaveOpen)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override void SetLength(long value)
	{
	}

	public sealed override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state)
	{
		return null;
	}

	public sealed override void EndWrite(IAsyncResult asyncResult)
	{
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	private static Task GetFlushResultAsTask(ValueTask<FlushResult> valueTask)
	{
		return null;
	}
}
