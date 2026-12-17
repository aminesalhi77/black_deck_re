namespace System.Buffers;

public abstract class ReadOnlySequenceSegment
{
	[CompilerGenerated]
	private ReadOnlyMemory<T> <Memory>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ReadOnlySequenceSegment<T> <Next>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private long <RunningIndex>k__BackingField; //Field offset: 0x0

	public ReadOnlyMemory<T> Memory
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public ReadOnlySequenceSegment<T> Next
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public long RunningIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected ReadOnlySequenceSegment`1() { }

	[CompilerGenerated]
	public ReadOnlyMemory<T> get_Memory() { }

	[CompilerGenerated]
	public ReadOnlySequenceSegment<T> get_Next() { }

	[CompilerGenerated]
	public long get_RunningIndex() { }

	[CompilerGenerated]
	protected void set_Memory(ReadOnlyMemory<T> value) { }

	[CompilerGenerated]
	protected void set_Next(ReadOnlySequenceSegment<T> value) { }

	[CompilerGenerated]
	protected void set_RunningIndex(long value) { }

}

