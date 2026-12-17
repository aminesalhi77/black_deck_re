namespace System.Text.Json.Serialization.Converters;

internal sealed class IEnumerableConverterFactory : JsonConverterFactory
{
	private static readonly IDictionaryConverter<IDictionary> s_converterForIDictionary; //Field offset: 0x0
	private static readonly IEnumerableConverter<IEnumerable> s_converterForIEnumerable; //Field offset: 0x8
	private static readonly IListConverter<IList> s_converterForIList; //Field offset: 0x10

	private static IEnumerableConverterFactory() { }

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public IEnumerableConverterFactory() { }

	public virtual bool CanConvert(Type typeToConvert) { }

	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:RequiresUnreferencedCode", Justification = "The ctor is marked RequiresUnreferencedCode.")]
	public virtual JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) { }

}

