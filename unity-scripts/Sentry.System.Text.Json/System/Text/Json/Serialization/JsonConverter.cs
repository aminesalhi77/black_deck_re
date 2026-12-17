using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization;

internal abstract class JsonConverter
{
	internal bool IsInternalConverterForNumberType;

	[CompilerGenerated]
	private ConstructorInfo ConstructorInfo__BackingField;

	internal abstract ConverterStrategy ConverterStrategy { get; }

	internal bool CanUseDirectReadOrWrite { get; set; }

	internal virtual bool CanHaveIdMetadata => false;

	internal bool CanBePolymorphic { get; set; }

	internal abstract Type? ElementType { get; }

	internal abstract Type? KeyType { get; }

	internal bool IsValueType { get; set; }

	internal bool IsInternalConverter { get; set; }

	internal virtual Type RuntimeType => null;

	internal abstract Type TypeToConvert { get; }

	internal virtual bool ConstructorIsParameterized { get; }

	internal ConstructorInfo? ConstructorInfo
	{
		[CompilerGenerated]
		get
		{
			return ConstructorInfo__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ConstructorInfo__BackingField = value;
		}
	}

	internal virtual bool RequiresDynamicMemberAccessors { get; }

	internal JsonConverter()
	{
	}

	public abstract bool CanConvert(Type typeToConvert);

	internal abstract JsonPropertyInfo CreateJsonPropertyInfo();

	internal abstract JsonParameterInfo CreateJsonParameterInfo();

	internal bool ShouldFlush(Utf8JsonWriter writer, ref WriteStack state)
	{
		return false;
	}

	internal abstract bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state);

	internal abstract bool WriteCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state);

	internal abstract void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty);

	internal virtual void Initialize(JsonSerializerOptions options, JsonTypeInfo jsonTypeInfo = null)
	{
	}
}
internal abstract class JsonConverter<T> : JsonConverter where T : notnull
{
	internal override ConverterStrategy ConverterStrategy => ConverterStrategy.None;

	internal override Type? KeyType => null;

	internal override Type? ElementType => null;

	public virtual bool HandleNull => false;

	private bool HandleNullOnRead { set; }

	internal bool HandleNullOnWrite { get; private set; }

	internal bool CanBeNull { get; }

	internal sealed override Type TypeToConvert => null;

	internal sealed override bool WriteCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	internal bool WriteCore(Utf8JsonWriter writer, in T value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	protected internal JsonConverter()
	{
	}

	public override bool CanConvert(Type typeToConvert)
	{
		return false;
	}

	internal sealed override JsonPropertyInfo CreateJsonPropertyInfo()
	{
		return null;
	}

	internal sealed override JsonParameterInfo CreateJsonParameterInfo()
	{
		return null;
	}

	internal sealed override bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	private static bool IsNull(T value)
	{
		return false;
	}

	internal bool TryWrite(Utf8JsonWriter writer, in T value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	internal bool TryWriteDataExtensionProperty(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	internal void VerifyWrite(int originalDepth, Utf8JsonWriter writer)
	{
	}

	public abstract void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options);

	public virtual void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
	}

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal sealed override void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal virtual void WriteNumberWithCustomHandling(Utf8JsonWriter writer, T value, JsonNumberHandling handling)
	{
	}
}
