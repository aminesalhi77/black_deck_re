namespace Sentry.Protocol.Envelopes;

[Nullable(0)]
[NullableContext(1)]
internal sealed class JsonSerializable : ISerializable
{
	[CompilerGenerated]
	private struct <SerializeAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		[Nullable(0)]
		public JsonSerializable <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredAsyncDisposable <>7__wrap1; //Field offset: 0x40
		[Nullable(0)]
		private object <>7__wrap2; //Field offset: 0x50
		private int <>7__wrap3; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x60
		private ConfiguredValueTaskAwaiter <>u__2; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly ISentryJsonSerializable <Source>k__BackingField; //Field offset: 0x10

	public ISentryJsonSerializable Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public JsonSerializable(ISentryJsonSerializable source) { }

	[CompilerGenerated]
	public ISentryJsonSerializable get_Source() { }

	public override void Serialize(Stream stream, IDiagnosticLogger logger) { }

	[AsyncStateMachine(typeof(<SerializeAsync>d__4))]
	public override Task SerializeAsync(Stream stream, IDiagnosticLogger logger, CancellationToken cancellationToken = null) { }

}

