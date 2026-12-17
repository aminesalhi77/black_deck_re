namespace System.Text.Json.Serialization;

internal sealed class IAsyncEnumerableConverterFactory : JsonConverterFactory
{

	public IAsyncEnumerableConverterFactory() { }

	public virtual bool CanConvert(Type typeToConvert) { }

	public virtual JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) { }

	private static Type GetAsyncEnumerableInterface(Type type) { }

}

