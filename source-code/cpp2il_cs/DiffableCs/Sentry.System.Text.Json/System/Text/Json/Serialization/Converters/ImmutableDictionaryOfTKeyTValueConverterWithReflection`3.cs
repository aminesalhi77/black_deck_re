namespace System.Text.Json.Serialization.Converters;

internal sealed class ImmutableDictionaryOfTKeyTValueConverterWithReflection : ImmutableDictionaryOfTKeyTValueConverter<TCollection, TKey, TValue>
{

	internal virtual bool RequiresDynamicMemberAccessors
	{
		internal get { } //Length: 8
	}

	[RequiresUnreferencedCode("System.Collections.Immutable converters use Reflection to find and create Immutable Collection types, which requires unreferenced code.")]
	public ImmutableDictionaryOfTKeyTValueConverterWithReflection`3() { }

	internal virtual bool get_RequiresDynamicMemberAccessors() { }

	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:RequiresUnreferencedCode", Justification = "The ctor is marked RequiresUnreferencedCode.")]
	internal virtual void Initialize(JsonSerializerOptions options, JsonTypeInfo jsonTypeInfo = null) { }

}

