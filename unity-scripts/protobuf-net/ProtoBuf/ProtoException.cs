using System;
using System.Runtime.Serialization;

namespace ProtoBuf;

[Serializable]
public class ProtoException : Exception
{
	public ProtoException()
	{
	}

	public ProtoException(string message)
	{
	}

	protected ProtoException(SerializationInfo info, StreamingContext context)
	{
	}
}
