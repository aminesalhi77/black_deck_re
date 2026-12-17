namespace System.Text.Json.Serialization.Converters;

internal sealed class NullableConverterFactory : JsonConverterFactory
{

	public NullableConverterFactory() { }

	public virtual bool CanConvert(Type typeToConvert) { }

	public virtual JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) { }

	public static JsonConverter CreateValueConverter(Type valueTypeToConvert, JsonConverter valueConverter) { }

	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2055:MakeGenericType", Justification = "'NullableConverter<T> where T : struct' implies 'T : new()', so the trimmer is warning calling MakeGenericType here because valueTypeToConvert's constructors are not annotated. But NullableConverter doesn't call new T(), so this is safe.")]
	private static Type GetNullableConverterType(Type valueTypeToConvert) { }

}

