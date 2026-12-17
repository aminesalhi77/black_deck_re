namespace System.Text.Json.Serialization;

internal sealed class IAsyncEnumerableConverterFactory : JsonConverterFactory
{
	public override bool CanConvert(Type typeToConvert)
	{
		return false;
	}

	public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
	{
		return null;
	}

	private static Type GetAsyncEnumerableInterface(Type type)
	{
		return null;
	}
}
