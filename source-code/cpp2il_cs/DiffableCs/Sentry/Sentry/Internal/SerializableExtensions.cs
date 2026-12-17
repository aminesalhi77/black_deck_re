namespace Sentry.Internal;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class SerializableExtensions
{
	[CompilerGenerated]
	private struct <SerializeToStringAsync>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ISystemClock clock; //Field offset: 0x20
		[Nullable(0)]
		public ISerializable serializable; //Field offset: 0x28
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		[Nullable(0)]
		private MemoryStream <stream>5__2; //Field offset: 0x40
		[Nullable(0)]
		private MemoryStream <>7__wrap2; //Field offset: 0x48
		[Nullable(0)]
		private StreamReader <reader>5__4; //Field offset: 0x50
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x58
		[Nullable(0)]
		private ConfiguredTaskAwaiter<String> <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[Extension]
	public static string SerializeToString(ISerializable serializable, IDiagnosticLogger logger, ISystemClock clock = null) { }

	[AsyncStateMachine(typeof(<SerializeToStringAsync>d__0))]
	[Extension]
	public static Task<String> SerializeToStringAsync(ISerializable serializable, IDiagnosticLogger logger, ISystemClock clock = null, CancellationToken cancellationToken = null) { }

}

