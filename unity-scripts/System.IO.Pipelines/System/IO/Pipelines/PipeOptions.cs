using System.Buffers;

namespace System.IO.Pipelines;

public class PipeOptions
{
	public static PipeOptions Default { get; }

	public bool UseSynchronizationContext { get; }

	public long PauseWriterThreshold { get; }

	public long ResumeWriterThreshold { get; }

	public int MinimumSegmentSize { get; }

	public PipeScheduler WriterScheduler { get; }

	public PipeScheduler ReaderScheduler { get; }

	public MemoryPool<byte> Pool { get; }

	internal bool IsDefaultSharedMemoryPool { get; }

	internal int InitialSegmentPoolSize { get; }

	internal int MaxSegmentPoolSize { get; }

	public PipeOptions(MemoryPool<byte>? pool = null, PipeScheduler? readerScheduler = null, PipeScheduler? writerScheduler = null, long pauseWriterThreshold = -1L, long resumeWriterThreshold = -1L, int minimumSegmentSize = -1, bool useSynchronizationContext = true)
	{
	}
}
