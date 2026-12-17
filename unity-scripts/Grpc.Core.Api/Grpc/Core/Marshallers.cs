using System;

namespace Grpc.Core;

public static class Marshallers
{
	public static Marshaller<T> Create<T>(Action<T, SerializationContext> serializer, Func<DeserializationContext, T> deserializer) where T : notnull
	{
		return null;
	}
}
