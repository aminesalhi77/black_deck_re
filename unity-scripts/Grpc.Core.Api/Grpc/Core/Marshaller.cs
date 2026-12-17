using System;

namespace Grpc.Core;

public class Marshaller<T> where T : notnull
{
	private readonly Func<T, byte[]> serializer;

	private readonly Func<byte[], T> deserializer;

	private readonly Action<T, SerializationContext> contextualSerializer;

	private readonly Func<DeserializationContext, T> contextualDeserializer;

	public Action<T, SerializationContext> ContextualSerializer => null;

	public Func<DeserializationContext, T> ContextualDeserializer => null;

	public Marshaller(Action<T, SerializationContext> serializer, Func<DeserializationContext, T> deserializer)
	{
	}
}
