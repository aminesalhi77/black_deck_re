namespace System.Runtime.Serialization;

[ComVisible(True)]
public interface IFormatter
{

	public object Deserialize(Stream serializationStream) { }

}

