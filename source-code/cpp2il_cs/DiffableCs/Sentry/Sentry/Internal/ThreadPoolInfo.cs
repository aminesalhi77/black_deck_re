namespace Sentry.Internal;

internal sealed class ThreadPoolInfo : ISentryJsonSerializable
{
	[CompilerGenerated]
	private readonly int <MinWorkerThreads>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MinCompletionPortThreads>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <MaxWorkerThreads>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <MaxCompletionPortThreads>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <AvailableWorkerThreads>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <AvailableCompletionPortThreads>k__BackingField; //Field offset: 0x24

	public int AvailableCompletionPortThreads
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int AvailableWorkerThreads
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int MaxCompletionPortThreads
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int MaxWorkerThreads
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int MinCompletionPortThreads
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int MinWorkerThreads
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ThreadPoolInfo(int minWorkerThreads, int minCompletionPortThreads, int maxWorkerThreads, int maxCompletionPortThreads, int availableWorkerThreads, int availableCompletionPortThreads) { }

	[CompilerGenerated]
	public int get_AvailableCompletionPortThreads() { }

	[CompilerGenerated]
	public int get_AvailableWorkerThreads() { }

	[CompilerGenerated]
	public int get_MaxCompletionPortThreads() { }

	[CompilerGenerated]
	public int get_MaxWorkerThreads() { }

	[CompilerGenerated]
	public int get_MinCompletionPortThreads() { }

	[CompilerGenerated]
	public int get_MinWorkerThreads() { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

