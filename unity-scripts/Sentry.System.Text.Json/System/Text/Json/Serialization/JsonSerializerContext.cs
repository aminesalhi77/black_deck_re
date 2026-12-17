using System.ComponentModel;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization;

[EditorBrowsable(EditorBrowsableState.Never)]
internal abstract class JsonSerializerContext
{
	private bool? _canUseSerializationLogic;

	internal JsonSerializerOptions _options;

	public JsonSerializerOptions Options => null;

	internal bool CanUseSerializationLogic => false;

	protected abstract JsonSerializerOptions? GeneratedSerializerOptions { get; }

	protected JsonSerializerContext(JsonSerializerOptions? options)
	{
	}

	public abstract JsonTypeInfo GetTypeInfo(Type type);
}
