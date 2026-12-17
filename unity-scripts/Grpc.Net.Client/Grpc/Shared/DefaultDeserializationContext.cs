using System.Buffers;
using Grpc.Core;

namespace Grpc.Shared;

internal sealed class DefaultDeserializationContext : DeserializationContext
{
	private ReadOnlySequence<byte>? _payload;

	public void SetPayload(in ReadOnlySequence<byte>? payload)
	{
	}

	public override byte[] PayloadAsNewBuffer()
	{
		return null;
	}

	public override ReadOnlySequence<byte> PayloadAsReadOnlySequence()
	{
		return default;
	}
}
