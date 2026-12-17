namespace PlayFab;

public interface ISerializerPlugin : IPlayFabPlugin
{
	T DeserializeObject<T>(string serialized) where T : notnull;

	T DeserializeObject<T>(string serialized, object serializerStrategy) where T : notnull;

	object DeserializeObject(string serialized);

	string SerializeObject(object obj);

	string SerializeObject(object obj, object serializerStrategy);
}
