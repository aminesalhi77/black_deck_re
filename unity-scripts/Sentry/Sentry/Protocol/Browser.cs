using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol;

public sealed class Browser : ISentryJsonSerializable, ICloneable<Browser>, IUpdatable<Browser>, IUpdatable
{
	public string? Name { get; set; }

	public string? Version { get; set; }

	Browser ICloneable<Browser>.Clone()
	{
		return null;
	}

	void IUpdatable.UpdateFrom(object source)
	{
	}

	void IUpdatable<Browser>.UpdateFrom(Browser source)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? _)
	{
	}

	public static Browser FromJson(JsonElement json)
	{
		return null;
	}
}
