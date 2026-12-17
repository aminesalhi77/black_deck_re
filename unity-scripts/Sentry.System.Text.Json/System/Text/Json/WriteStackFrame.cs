using System.Collections;
using System.Diagnostics;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json;

[DebuggerDisplay("ConverterStrategy.{JsonTypeInfo.PropertyInfoForTypeInfo.ConverterStrategy}, {JsonTypeInfo.Type.Name}")]
internal struct WriteStackFrame
{
	public IEnumerator CollectionEnumerator;

	public IAsyncDisposable AsyncDisposable;

	public bool AsyncEnumeratorIsPendingCompletion;

	public JsonPropertyInfo DeclaredJsonPropertyInfo;

	public bool IsWritingExtensionDataProperty;

	public JsonTypeInfo JsonTypeInfo;

	public int OriginalDepth;

	public bool ProcessedStartToken;

	public bool ProcessedEndToken;

	public StackFramePropertyState PropertyState;

	public int EnumeratorIndex;

	public string JsonPropertyNameAsString;

	public MetadataPropertyName MetadataPropertyName;

	private JsonPropertyInfo PolymorphicJsonPropertyInfo;

	public JsonNumberHandling? NumberHandling;

	public void EndDictionaryElement()
	{
	}

	public void EndProperty()
	{
	}

	public JsonPropertyInfo GetPolymorphicJsonPropertyInfo()
	{
		return null;
	}

	public JsonConverter InitializeReEntry(Type type, JsonSerializerOptions options)
	{
		return null;
	}
}
