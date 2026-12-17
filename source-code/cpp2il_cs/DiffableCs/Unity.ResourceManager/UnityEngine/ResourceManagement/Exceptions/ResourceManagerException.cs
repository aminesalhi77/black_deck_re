namespace UnityEngine.ResourceManagement.Exceptions;

[Nullable(0)]
[NullableContext(1)]
public class ResourceManagerException : Exception
{

	public ResourceManagerException() { }

	public ResourceManagerException(string message) { }

	public ResourceManagerException(string message, Exception innerException) { }

	protected ResourceManagerException(SerializationInfo message, StreamingContext context) { }

	public virtual string ToString() { }

}

