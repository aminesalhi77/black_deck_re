using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public class InternalBufferOverflowException : SystemException
{
	public InternalBufferOverflowException()
	{
	}

	public InternalBufferOverflowException(string message)
	{
	}

	protected InternalBufferOverflowException(SerializationInfo info, StreamingContext context)
	{
	}

	public InternalBufferOverflowException(string message, Exception inner)
	{
	}
}
