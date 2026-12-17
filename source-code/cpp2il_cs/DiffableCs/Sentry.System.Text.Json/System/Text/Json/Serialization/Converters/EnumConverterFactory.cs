namespace System.Text.Json.Serialization.Converters;

internal sealed class EnumConverterFactory : JsonConverterFactory
{

	public EnumConverterFactory() { }

	public virtual bool CanConvert(Type type) { }

	internal static JsonConverter Create(Type enumType, EnumConverterOptions converterOptions, JsonSerializerOptions serializerOptions) { }

	public virtual JsonConverter CreateConverter(Type type, JsonSerializerOptions options) { }

	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2055:MakeGenericType", Justification = "'EnumConverter<T> where T : struct' implies 'T : new()', so the trimmer is warning calling MakeGenericType here because enumType's constructors are not annotated. But EnumConverter doesn't call new T(), so this is safe.")]
	private static Type GetEnumConverterType(Type enumType) { }

}

