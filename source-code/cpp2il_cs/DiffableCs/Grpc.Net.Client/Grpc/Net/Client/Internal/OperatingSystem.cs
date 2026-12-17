namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class OperatingSystem : IOperatingSystem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Boolean> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__16_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public bool windowsServer; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal bool <.ctor>b__1() { }

	}

	public static readonly OperatingSystem Instance; //Field offset: 0x0
	private readonly Lazy<Boolean> _isWindowsServer; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsBrowser>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsAndroid>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private readonly bool <IsWindows>k__BackingField; //Field offset: 0x1A
	[CompilerGenerated]
	private readonly Version <OSVersion>k__BackingField; //Field offset: 0x20

	public override bool IsAndroid
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsBrowser
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsWindows
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsWindowsServer
	{
		 get { } //Length: 80
	}

	public override Version OSVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static OperatingSystem() { }

	private OperatingSystem() { }

	[CompilerGenerated]
	public override bool get_IsAndroid() { }

	[CompilerGenerated]
	public override bool get_IsBrowser() { }

	[CompilerGenerated]
	public override bool get_IsWindows() { }

	public override bool get_IsWindowsServer() { }

	[CompilerGenerated]
	public override Version get_OSVersion() { }

}

