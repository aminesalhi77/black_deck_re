namespace Sentry.Protocol.Envelopes;

[Nullable(0)]
[NullableContext(1)]
public sealed class Envelope : ISerializable, IDisposable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, Dictionary`2<String, Object>> <0>__GetDictionaryOrNull; //Field offset: 0x0

	}

	[CompilerGenerated]
	private struct <DeserializeAsync>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Envelope> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		private IReadOnlyDictionary<String, Object> <header>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<EnvelopeItem> <items>5__3; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 2})]
		private ConfiguredTaskAwaiter<IReadOnlyDictionary<String, Object>> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<EnvelopeItem> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeserializeHeaderAsync>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 2})]
		public AsyncTaskMethodBuilder<IReadOnlyDictionary`2<String, Object>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<Byte[]> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SerializeAsync>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Envelope <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Stream stream; //Field offset: 0x28
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x30
		[Nullable(0)]
		public ISystemClock clock; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<EnvelopeItem> <>7__wrap1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SerializeHeaderAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		[Nullable(0)]
		public Envelope <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ISystemClock clock; //Field offset: 0x30
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		[Nullable(0)]
		private Utf8JsonWriter <>7__wrap1; //Field offset: 0x48
		[Nullable(0)]
		private object <>7__wrap2; //Field offset: 0x50
		private int <>7__wrap3; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x60
		private ValueTaskAwaiter <>u__2; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly IReadOnlyDictionary<String, String> SdkHeader; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private static readonly IReadOnlyDictionary<String, Object> DefaultHeader; //Field offset: 0x8
	private Nullable<SentryId> _eventId; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly IReadOnlyDictionary<String, Object> <Header>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyList<EnvelopeItem> <Items>k__BackingField; //Field offset: 0x30

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<String, Object> Header
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<EnvelopeItem> Items
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static Envelope() { }

	public Envelope(IReadOnlyDictionary<String, Object> header, IReadOnlyList<EnvelopeItem> items) { }

	private Envelope(Nullable<SentryId> eventId, IReadOnlyDictionary<String, Object> header, IReadOnlyList<EnvelopeItem> items) { }

	[NullableContext(2)]
	private static Dictionary<String, Object> CreateHeader(SentryId eventId, DynamicSamplingContext dsc) { }

	private static Dictionary<String, Object> CreateHeader(SentryId eventId, int extraCapacity = 0) { }

	[AsyncStateMachine(typeof(<DeserializeAsync>d__31))]
	public static Task<Envelope> DeserializeAsync(Stream stream, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<DeserializeHeaderAsync>d__30))]
	private static Task<IReadOnlyDictionary`2<String, Object>> DeserializeHeaderAsync(Stream stream, CancellationToken cancellationToken = null) { }

	public override void Dispose() { }

	internal static Envelope FromClientReport(ClientReport clientReport) { }

	public static Envelope FromEvent(SentryEvent event, IDiagnosticLogger logger = null, IReadOnlyCollection<SentryAttachment> attachments = null, SessionUpdate sessionUpdate = null) { }

	public static Envelope FromSession(SessionUpdate sessionUpdate) { }

	public static Envelope FromTransaction(SentryTransaction transaction) { }

	[CompilerGenerated]
	public IReadOnlyDictionary<String, Object> get_Header() { }

	[CompilerGenerated]
	public IReadOnlyList<EnvelopeItem> get_Items() { }

	public override void Serialize(Stream stream, IDiagnosticLogger logger) { }

	internal void Serialize(Stream stream, IDiagnosticLogger logger, ISystemClock clock) { }

	[AsyncStateMachine(typeof(<SerializeAsync>d__14))]
	internal Task SerializeAsync(Stream stream, IDiagnosticLogger logger, ISystemClock clock, CancellationToken cancellationToken = null) { }

	public override Task SerializeAsync(Stream stream, IDiagnosticLogger logger, CancellationToken cancellationToken = null) { }

	private void SerializeHeader(Stream stream, IDiagnosticLogger logger, ISystemClock clock) { }

	[AsyncStateMachine(typeof(<SerializeHeaderAsync>d__11))]
	private Task SerializeHeaderAsync(Stream stream, IDiagnosticLogger logger, ISystemClock clock, CancellationToken cancellationToken) { }

	[NullableContext(2)]
	internal Nullable<SentryId> TryGetEventId(IDiagnosticLogger logger) { }

	internal Envelope WithItem(EnvelopeItem item) { }

}

