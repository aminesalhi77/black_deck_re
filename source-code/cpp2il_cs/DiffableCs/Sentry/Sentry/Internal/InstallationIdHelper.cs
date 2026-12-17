namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class InstallationIdHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkInterface, Boolean> <>9__6_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<NetworkInterface, String> <>9__6_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <TryGetHardwareInstallationId>b__6_0(NetworkInterface nic) { }

		[NullableContext(0)]
		internal string <TryGetHardwareInstallationId>b__6_1(NetworkInterface nic) { }

	}

	[CompilerGenerated]
	private SentryOptions <options>P; //Field offset: 0x10
	private readonly object _installationIdLock; //Field offset: 0x18
	[Nullable(2)]
	private string _installationId; //Field offset: 0x20

	public InstallationIdHelper(SentryOptions options) { }

	internal static string GetMachineNameInstallationId() { }

	[NullableContext(2)]
	private string TryGetHardwareInstallationId() { }

	[NullableContext(2)]
	public string TryGetInstallationId() { }

	[NullableContext(2)]
	private string TryGetPersistentInstallationId() { }

}

