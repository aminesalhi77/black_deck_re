namespace PlayFab.Json;

[GeneratedCode("simple-json", "1.0.0")]
[NullableContext(1)]
public interface IJsonSerializerStrategy
{

	public object DeserializeObject(object value, Type type) { }

	public bool TrySerializeNonPrimitiveObject(object input, out object output) { }

}

