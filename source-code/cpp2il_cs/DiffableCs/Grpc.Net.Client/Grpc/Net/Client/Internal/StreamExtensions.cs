namespace Grpc.Net.Client.Internal;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class StreamExtensions
{
	[CompilerGenerated]
	private sealed class <>c__4
	{
		[Nullable(0)]
		public static readonly <>c__4<TResponse> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, ICompressionProvider>, String> <>9__4_0; //Field offset: 0x0

		private static <>c__4`1() { }

		public <>c__4`1() { }

		[NullableContext(0)]
		internal string <ReadMessageAsync>b__4_0(KeyValuePair<String, ICompressionProvider> c) { }

	}

	[CompilerGenerated]
	private struct <ReadMessageAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncValueTaskMethodBuilder<TResponse> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public GrpcCall call; //Field offset: 0x0
		public CancellationToken cancellationToken; //Field offset: 0x0
		[Nullable(0)]
		public Stream responseStream; //Field offset: 0x0
		[Nullable(0)]
		public string grpcEncoding; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Func<DeserializationContext, TResponse> deserializer; //Field offset: 0x0
		public bool singleMessage; //Field offset: 0x0
		[Nullable(0)]
		private Byte[] <buffer>5__2; //Field offset: 0x0
		private int <received>5__3; //Field offset: 0x0
		private bool <compressed>5__4; //Field offset: 0x0
		private int <length>5__5; //Field offset: 0x0
		[Nullable(0)]
		private TResponse <message>5__6; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredValueTaskAwaiter<Int32> <>u__1; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadMessageContentAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int length; //Field offset: 0x20
		[Nullable(0)]
		public Stream responseStream; //Field offset: 0x28
		[Nullable(0)]
		public Memory<Byte> messageData; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x40
		private int <received>5__2; //Field offset: 0x48
		[Nullable(0)]
		private ConfiguredValueTaskAwaiter<Int32> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteMessageAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GrpcCall call; //Field offset: 0x20
		[Nullable(0)]
		public Stream stream; //Field offset: 0x28
		[Nullable(0)]
		public ReadOnlyMemory<Byte> data; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x40
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteMessageAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public GrpcCall call; //Field offset: 0x0
		public CallOptions callOptions; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public Action<TMessage, SerializationContext> serializer; //Field offset: 0x0
		[Nullable(0)]
		public TMessage message; //Field offset: 0x0
		[Nullable(0)]
		public Stream stream; //Field offset: 0x0
		[Nullable(0)]
		private GrpcCallSerializationContext <serializationContext>5__2; //Field offset: 0x0
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly Status ReceivedMessageExceedsLimitStatus; //Field offset: 0x0
	private static readonly Status NoMessageEncodingMessageStatus; //Field offset: 0x18
	private static readonly Status IdentityMessageEncodingMessageStatus; //Field offset: 0x30

	private static StreamExtensions() { }

	private static Status CreateUnknownMessageEncodingMessageStatus(string unsupportedEncoding, IEnumerable<String> supportedEncodings) { }

	private static bool IsCancellationException(Exception ex) { }

	private static bool ReadCompressedFlag(byte flag) { }

	[AsyncStateMachine(typeof(<ReadMessageAsync>d__4`1))]
	[Extension]
	public static ValueTask<TResponse> ReadMessageAsync(Stream responseStream, GrpcCall call, Func<DeserializationContext, TResponse> deserializer, string grpcEncoding, bool singleMessage, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadMessageContentAsync>d__6))]
	private static Task ReadMessageContentAsync(Stream responseStream, Memory<Byte> messageData, int length, CancellationToken cancellationToken) { }

	[NullableContext(0)]
	private static int ReadMessageLength(Span<Byte> header) { }

	private static bool TryCreateCallCompleteException(Exception originalException, GrpcCall call, out Exception exception) { }

	private static bool TryDecompressMessage(ILogger logger, string compressionEncoding, Dictionary<String, ICompressionProvider> compressionProviders, Byte[] messageData, int length, out ReadOnlySequence<Byte>& result) { }

	[AsyncStateMachine(typeof(<WriteMessageAsync>d__9`1))]
	[Extension]
	public static Task WriteMessageAsync(Stream stream, GrpcCall call, TMessage message, Action<TMessage, SerializationContext> serializer, CallOptions callOptions) { }

	[AsyncStateMachine(typeof(<WriteMessageAsync>d__10))]
	[Extension]
	public static Task WriteMessageAsync(Stream stream, GrpcCall call, ReadOnlyMemory<Byte> data, CancellationToken cancellationToken) { }

}

