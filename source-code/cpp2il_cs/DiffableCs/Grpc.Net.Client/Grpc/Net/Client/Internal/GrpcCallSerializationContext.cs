namespace Grpc.Net.Client.Internal;

internal sealed class GrpcCallSerializationContext : SerializationContext, IBufferWriter<Byte>
{
	private enum InternalState
	{
		Initialized = 0,
		CompleteArray = 1,
		IncompleteBufferWriter = 2,
		CompleteBufferWriter = 3,
	}

	private static readonly Status SendingMessageExceedsLimitStatus; //Field offset: 0x0
	[Nullable(1)]
	private readonly GrpcCall _call; //Field offset: 0x10
	private InternalState _state; //Field offset: 0x18
	private Nullable<Int32> _payloadLength; //Field offset: 0x1C
	[Nullable(2)]
	private ICompressionProvider _compressionProvider; //Field offset: 0x28
	[Nullable(2)]
	private ArrayBufferWriter<Byte> _bufferWriter; //Field offset: 0x30
	[Nullable(2)]
	private Byte[] _buffer; //Field offset: 0x38
	private int _bufferPosition; //Field offset: 0x40
	[CompilerGenerated]
	private CallOptions <CallOptions>k__BackingField; //Field offset: 0x48

	public CallOptions CallOptions
	{
		[CompilerGenerated]
		 get { } //Length: 28
		[CompilerGenerated]
		 set { } //Length: 40
	}

	private static GrpcCallSerializationContext() { }

	[NullableContext(1)]
	public GrpcCallSerializationContext(GrpcCall call) { }

	public override void Advance(int count) { }

	public virtual void Complete() { }

	[NullableContext(1)]
	public virtual void Complete(Byte[] payload) { }

	private ReadOnlySpan<Byte> CompressMessage(ReadOnlySpan<Byte> messageData) { }

	private void EnsureMessageSizeAllowed(int payloadLength) { }

	[CompilerGenerated]
	public CallOptions get_CallOptions() { }

	[NullableContext(1)]
	public virtual IBufferWriter<Byte> GetBufferWriter() { }

	public override Span<Byte> GetSpan(int sizeHint = 0) { }

	public ReadOnlyMemory<Byte> GetWrittenPayload() { }

	public void Initialize() { }

	private bool IsDirectSerializationSupported(out int payloadLength) { }

	public void Reset() { }

	[NullableContext(1)]
	private IBufferWriter<Byte> ResolveBufferWriter() { }

	[NullableContext(2)]
	private ICompressionProvider ResolveCompressionProvider() { }

	[CompilerGenerated]
	public void set_CallOptions(CallOptions value) { }

	public virtual void SetPayloadLength(int payloadLength) { }

	private static void ThrowInvalidState(InternalState state) { }

	private static void WriteHeader(Span<Byte> headerData, int length, bool compress) { }

	private void WriteMessage(ReadOnlySpan<Byte> data) { }

}

