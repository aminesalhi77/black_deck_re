namespace System.Text.Json.Serialization.Converters;

internal sealed class LargeObjectWithParameterizedConstructorConverterWithReflection : LargeObjectWithParameterizedConstructorConverter<T>
{

	internal virtual bool RequiresDynamicMemberAccessors
	{
		internal get { } //Length: 8
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public LargeObjectWithParameterizedConstructorConverterWithReflection`1() { }

	internal virtual bool get_RequiresDynamicMemberAccessors() { }

	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:RequiresUnreferencedCode", Justification = "The ctor is marked RequiresUnreferencedCode.")]
	internal virtual void Initialize(JsonSerializerOptions options, JsonTypeInfo jsonTypeInfo = null) { }

}

