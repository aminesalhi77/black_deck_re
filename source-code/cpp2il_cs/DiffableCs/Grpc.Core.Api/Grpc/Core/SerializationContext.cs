namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
public abstract class SerializationContext
{

	protected SerializationContext() { }

	public override void Complete(Byte[] payload) { }

	public override void Complete() { }

	public override IBufferWriter<Byte> GetBufferWriter() { }

	public override void SetPayloadLength(int payloadLength) { }

}

