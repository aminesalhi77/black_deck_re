using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using Grpc.Core;
using Grpc.Net.Compression;

namespace Grpc.Net.Client.Internal;

internal sealed class GrpcCallSerializationContext : SerializationContext, IBufferWriter<byte>
{
	private enum InternalState : byte
	{
		Initialized = 0,
		CompleteArray = 1,
		IncompleteBufferWriter = 2,
		CompleteBufferWriter = 3
	}

	private static readonly Status SendingMessageExceedsLimitStatus;

	private readonly GrpcCall _call;

	private InternalState _state;

	private int? _payloadLength;

	private ICompressionProvider? _compressionProvider;

	private ArrayBufferWriter<byte>? _bufferWriter;

	private byte[]? _buffer;

	private int _bufferPosition;

	public CallOptions CallOptions { get; set; }

	private bool IsDirectSerializationSupported(out int payloadLength)
	{
		payloadLength = default;
		return false;
	}

	public GrpcCallSerializationContext(GrpcCall call)
	{
	}

	public void Initialize()
	{
	}

	public void Reset()
	{
	}

	public ReadOnlyMemory<byte> GetWrittenPayload()
	{
		return default;
	}

	private ICompressionProvider? ResolveCompressionProvider()
	{
		return null;
	}

	public override void SetPayloadLength(int payloadLength)
	{
	}

	public override void Complete(byte[] payload)
	{
	}

	private static void WriteHeader(Span<byte> headerData, int length, bool compress)
	{
	}

	public override IBufferWriter<byte> GetBufferWriter()
	{
		return null;
	}

	private IBufferWriter<byte> ResolveBufferWriter()
	{
		return null;
	}

	private void EnsureMessageSizeAllowed(int payloadLength)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ThrowInvalidState(InternalState state)
	{
	}

	public override void Complete()
	{
	}

	private void WriteMessage(ReadOnlySpan<byte> data)
	{
	}

	private ReadOnlySpan<byte> CompressMessage(ReadOnlySpan<byte> messageData)
	{
		return default;
	}

	public void Advance(int count)
	{
	}

	public Span<byte> GetSpan(int sizeHint = 0)
	{
		return default;
	}
}
