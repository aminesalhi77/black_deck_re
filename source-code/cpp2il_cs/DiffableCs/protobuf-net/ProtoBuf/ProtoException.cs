namespace ProtoBuf;

public class ProtoException : Exception
{

	public ProtoException() { }

	public ProtoException(string message) { }

	protected ProtoException(SerializationInfo info, StreamingContext context) { }

}

