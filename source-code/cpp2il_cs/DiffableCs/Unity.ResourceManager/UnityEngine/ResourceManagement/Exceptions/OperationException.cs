namespace UnityEngine.ResourceManagement.Exceptions;

[Nullable(0)]
[NullableContext(1)]
public class OperationException : Exception
{

	public OperationException(string message, Exception innerException = null) { }

	public virtual string ToString() { }

}

