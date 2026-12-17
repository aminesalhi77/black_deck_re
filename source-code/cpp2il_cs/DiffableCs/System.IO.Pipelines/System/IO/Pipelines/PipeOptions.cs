namespace System.IO.Pipelines;

[Nullable(0)]
[NullableContext(1)]
public class PipeOptions
{
	[CompilerGenerated]
	private static readonly PipeOptions <Default>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <UseSynchronizationContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <PauseWriterThreshold>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <ResumeWriterThreshold>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <MinimumSegmentSize>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly PipeScheduler <WriterScheduler>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly PipeScheduler <ReaderScheduler>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly MemoryPool<Byte> <Pool>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <IsDefaultSharedMemoryPool>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <InitialSegmentPoolSize>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly int <MaxSegmentPoolSize>k__BackingField; //Field offset: 0x50

	public static PipeOptions Default
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	internal int InitialSegmentPoolSize
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal bool IsDefaultSharedMemoryPool
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal int MaxSegmentPoolSize
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public int MinimumSegmentSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long PauseWriterThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MemoryPool<Byte> Pool
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PipeScheduler ReaderScheduler
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long ResumeWriterThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool UseSynchronizationContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PipeScheduler WriterScheduler
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static PipeOptions() { }

	[NullableContext(2)]
	public PipeOptions(MemoryPool<Byte> pool = null, PipeScheduler readerScheduler = null, PipeScheduler writerScheduler = null, long pauseWriterThreshold = -1, long resumeWriterThreshold = -1, int minimumSegmentSize = -1, bool useSynchronizationContext = true) { }

	[CompilerGenerated]
	public static PipeOptions get_Default() { }

	[CompilerGenerated]
	internal int get_InitialSegmentPoolSize() { }

	[CompilerGenerated]
	internal bool get_IsDefaultSharedMemoryPool() { }

	[CompilerGenerated]
	internal int get_MaxSegmentPoolSize() { }

	[CompilerGenerated]
	public int get_MinimumSegmentSize() { }

	[CompilerGenerated]
	public long get_PauseWriterThreshold() { }

	[CompilerGenerated]
	public MemoryPool<Byte> get_Pool() { }

	[CompilerGenerated]
	public PipeScheduler get_ReaderScheduler() { }

	[CompilerGenerated]
	public long get_ResumeWriterThreshold() { }

	[CompilerGenerated]
	public bool get_UseSynchronizationContext() { }

	[CompilerGenerated]
	public PipeScheduler get_WriterScheduler() { }

}

