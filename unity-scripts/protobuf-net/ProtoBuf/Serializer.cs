using System;

namespace ProtoBuf;

public static class Serializer
{
	public delegate Type TypeResolver(int fieldNumber);
}
