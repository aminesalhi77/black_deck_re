namespace SRDebugger.Services.Implementation;

[Nullable(0)]
[NullableContext(1)]
[Service(typeof(IConsoleService))]
public class StandardConsoleService : IConsoleService, IDisposable
{
	private readonly bool _collapseEnabled; //Field offset: 0x10
	private bool _hasCleared; //Field offset: 0x11
	private readonly CircularBuffer<ConsoleEntry> _allConsoleEntries; //Field offset: 0x18
	private CircularBuffer<ConsoleEntry> _consoleEntries; //Field offset: 0x20
	private readonly object _threadLock; //Field offset: 0x28
	private ILogHandler _expectedLogHandler; //Field offset: 0x30
	[CompilerGenerated]
	private int <ErrorCount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <WarningCount>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private int <InfoCount>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ConsoleUpdatedEventHandler Updated; //Field offset: 0x48
	[CompilerGenerated]
	private ConsoleUpdatedEventHandler Error; //Field offset: 0x50

	public override event ConsoleUpdatedEventHandler Error
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event ConsoleUpdatedEventHandler Updated
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override IReadOnlyList<ConsoleEntry> AllEntries
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ConsoleEntry> Entries
	{
		 get { } //Length: 28
	}

	public private override int ErrorCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override int InfoCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override bool LoggingEnabled
	{
		 get { } //Length: 252
		 set { } //Length: 260
	}

	public override bool LogHandlerIsOverriden
	{
		 get { } //Length: 268
	}

	public private override int WarningCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public StandardConsoleService() { }

	[CompilerGenerated]
	public override void add_Error(ConsoleUpdatedEventHandler value) { }

	[CompilerGenerated]
	public override void add_Updated(ConsoleUpdatedEventHandler value) { }

	private void AdjustCounter(LogType type, int amount) { }

	public override void Clear() { }

	public override void Dispose() { }

	public override IReadOnlyList<ConsoleEntry> get_AllEntries() { }

	public override IReadOnlyList<ConsoleEntry> get_Entries() { }

	[CompilerGenerated]
	public override int get_ErrorCount() { }

	[CompilerGenerated]
	public override int get_InfoCount() { }

	public override bool get_LoggingEnabled() { }

	public override bool get_LogHandlerIsOverriden() { }

	[CompilerGenerated]
	public override int get_WarningCount() { }

	protected void OnEntryAdded(ConsoleEntry entry) { }

	protected void OnEntryDuplicated(ConsoleEntry entry) { }

	private void OnUpdated() { }

	[CompilerGenerated]
	public override void remove_Error(ConsoleUpdatedEventHandler value) { }

	[CompilerGenerated]
	public override void remove_Updated(ConsoleUpdatedEventHandler value) { }

	[CompilerGenerated]
	private void set_ErrorCount(int value) { }

	[CompilerGenerated]
	private void set_InfoCount(int value) { }

	public override void set_LoggingEnabled(bool value) { }

	[CompilerGenerated]
	private void set_WarningCount(int value) { }

	private void UnityLogCallback(string condition, string stackTrace, LogType type) { }

}

