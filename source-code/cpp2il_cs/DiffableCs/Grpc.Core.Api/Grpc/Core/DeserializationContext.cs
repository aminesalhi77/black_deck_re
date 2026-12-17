namespace Grpc.Core;

public abstract class DeserializationContext
{

	protected DeserializationContext() { }

	[NullableContext(1)]
	public override Byte[] PayloadAsNewBuffer() { }

	public override ReadOnlySequence<Byte> PayloadAsReadOnlySequence() { }

}

