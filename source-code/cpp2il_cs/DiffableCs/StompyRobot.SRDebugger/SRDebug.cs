//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public static class SRDebug
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<ConsoleEntry> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <GetDefaultCopyConsoleItemCallback>b__9_0(ConsoleEntry entry) { }

	}

	public const string Version = "1.12.1"; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <IsInitialized>k__BackingField; //Field offset: 0x0
	public static Action<ConsoleEntry> CopyConsoleItemCallback; //Field offset: 0x8

	public static IDebugService Instance
	{
		 get { } //Length: 100
	}

	public private static bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	private static SRDebug() { }

	public static IDebugService get_Instance() { }

	[CompilerGenerated]
	public static bool get_IsInitialized() { }

	public static Action<ConsoleEntry> GetDefaultCopyConsoleItemCallback() { }

	public static void Init() { }

	[CompilerGenerated]
	private static void set_IsInitialized(bool value) { }

}

