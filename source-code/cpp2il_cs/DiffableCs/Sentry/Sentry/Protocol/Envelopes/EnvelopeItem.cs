namespace Sentry.Protocol.Envelopes;

[Nullable(0)]
[NullableContext(1)]
public sealed class EnvelopeItem : ISerializable, IDisposable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, Dictionary`2<String, Object>> <0>__GetDictionaryOrNull; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, SentryEvent> <1>__FromJson; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JsonElement, UserFeedback> <2>__FromJson; //Field offset: 0x10
		[Nullable(0)]
		public static Func<JsonElement, SentryTransaction> <3>__FromJson; //Field offset: 0x18
		[Nullable(0)]
		public static Func<JsonElement, SessionUpdate> <4>__FromJson; //Field offset: 0x20
		[Nullable(0)]
		public static Func<JsonElement, ClientReport> <5>__FromJson; //Field offset: 0x28

	}

	[CompilerGenerated]
	private struct <BufferPayloadAsync>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<MemoryStream> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public EnvelopeItem <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private MemoryStream <buffer>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeserializeAsync>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<EnvelopeItem> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		private Dictionary<String, Object> <header>5__2; //Field offset: 0x30
		[Nullable(0)]
		private ISerializable <payload>5__3; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 2})]
		private ConfiguredTaskAwaiter<Dictionary<String, Object>> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<ISerializable> <>u__2; //Field offset: 0x50
		private ConfiguredTaskAwaiter <>u__3; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeserializeHeaderAsync>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 2})]
		public AsyncTaskMethodBuilder<Dictionary`2<String, Object>> <>t__builder; //Field offset: 0x8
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
	private struct <DeserializePayloadAsync>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ISerializable> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public IReadOnlyDictionary<String, Object> header; //Field offset: 0x20
		[Nullable(0)]
		public Stream stream; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<Byte[]> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SerializeAsync>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public EnvelopeItem <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		public Stream stream; //Field offset: 0x38
		[Nullable(0)]
		private MemoryStream <payloadBuffer>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<MemoryStream> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private MemoryStream <>7__wrap2; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SerializeHeaderAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public IReadOnlyDictionary<String, Object> header; //Field offset: 0x28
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
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly IReadOnlyDictionary<String, Object> <Header>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ISerializable <Payload>k__BackingField; //Field offset: 0x18

	internal DataCategory DataCategory
	{
		internal get { } //Length: 516
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<String, Object> Header
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ISerializable Payload
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EnvelopeItem(IReadOnlyDictionary<String, Object> header, ISerializable payload) { }

	private MemoryStream BufferPayload(IDiagnosticLogger logger) { }

	[AsyncStateMachine(typeof(<BufferPayloadAsync>d__27))]
	private Task<MemoryStream> BufferPayloadAsync(IDiagnosticLogger logger, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DeserializeAsync>d__47))]
	public static Task<EnvelopeItem> DeserializeAsync(Stream stream, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<DeserializeHeaderAsync>d__45))]
	private static Task<Dictionary`2<String, Object>> DeserializeHeaderAsync(Stream stream, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<DeserializePayloadAsync>d__46))]
	private static Task<ISerializable> DeserializePayloadAsync(Stream stream, IReadOnlyDictionary<String, Object> header, CancellationToken cancellationToken = null) { }

	public override void Dispose() { }

	internal static EnvelopeItem FromAttachment(SentryAttachment attachment, Stream stream) { }

	internal static EnvelopeItem FromClientReport(ClientReport report) { }

	public static EnvelopeItem FromEvent(SentryEvent event) { }

	internal static EnvelopeItem FromProfileInfo(ISerializable source) { }

	public static EnvelopeItem FromSession(SessionUpdate sessionUpdate) { }

	public static EnvelopeItem FromTransaction(SentryTransaction transaction) { }

	internal DataCategory get_DataCategory() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<String, Object> get_Header() { }

	[CompilerGenerated]
	public ISerializable get_Payload() { }

	public override void Serialize(Stream stream, IDiagnosticLogger logger) { }

	[AsyncStateMachine(typeof(<SerializeAsync>d__31))]
	public override Task SerializeAsync(Stream stream, IDiagnosticLogger logger, CancellationToken cancellationToken = null) { }

	private static void SerializeHeader(Stream stream, IReadOnlyDictionary<String, Object> header, IDiagnosticLogger logger) { }

	[AsyncStateMachine(typeof(<SerializeHeaderAsync>d__29))]
	private static Task SerializeHeaderAsync(Stream stream, IReadOnlyDictionary<String, Object> header, IDiagnosticLogger logger, CancellationToken cancellationToken) { }

	[NullableContext(2)]
	public string TryGetFileName() { }

	public Nullable<Int64> TryGetLength() { }

	internal Nullable<Int64> TryGetOrRecalculateLength() { }

	[NullableContext(2)]
	public string TryGetType() { }

}

