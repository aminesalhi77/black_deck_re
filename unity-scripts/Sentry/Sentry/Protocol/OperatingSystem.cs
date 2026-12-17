using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol;

public sealed class OperatingSystem : ISentryJsonSerializable, ICloneable<OperatingSystem>, IUpdatable<OperatingSystem>, IUpdatable
{
	public string? Name { get; set; }

	public string? Version { get; set; }

	public string? RawDescription { get; set; }

	public string? Build { get; set; }

	public string? KernelVersion { get; set; }

	public bool? Rooted { get; set; }

	OperatingSystem ICloneable<OperatingSystem>.Clone()
	{
		return null;
	}

	void IUpdatable.UpdateFrom(object source)
	{
	}

	void IUpdatable<OperatingSystem>.UpdateFrom(OperatingSystem source)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? _)
	{
	}

	public static OperatingSystem FromJson(JsonElement json)
	{
		return null;
	}
}
