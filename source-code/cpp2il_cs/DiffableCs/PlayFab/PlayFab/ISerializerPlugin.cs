namespace PlayFab;

[NullableContext(1)]
public interface ISerializerPlugin : IPlayFabPlugin
{

	public T DeserializeObject(string serialized) { }

	public T DeserializeObject(string serialized, object serializerStrategy) { }

	public object DeserializeObject(string serialized) { }

	public string SerializeObject(object obj) { }

	public string SerializeObject(object obj, object serializerStrategy) { }

}

