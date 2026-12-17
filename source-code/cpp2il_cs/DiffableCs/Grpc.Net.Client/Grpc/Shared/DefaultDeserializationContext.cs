namespace Grpc.Shared;

internal sealed class DefaultDeserializationContext : DeserializationContext
{
	private Nullable<ReadOnlySequence`1<Byte>> _payload; //Field offset: 0x10

	public DefaultDeserializationContext() { }

	[NullableContext(1)]
	public virtual Byte[] PayloadAsNewBuffer() { }

	public virtual ReadOnlySequence<Byte> PayloadAsReadOnlySequence() { }

	public void SetPayload(in Nullable<ReadOnlySequence`1<Byte>>& payload) { }

}

