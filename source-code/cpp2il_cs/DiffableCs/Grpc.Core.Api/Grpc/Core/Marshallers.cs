namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
public static class Marshallers
{

	public static Marshaller<T> Create(Action<T, SerializationContext> serializer, Func<DeserializationContext, T> deserializer) { }

}

