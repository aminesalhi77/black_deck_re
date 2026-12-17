using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol;

public sealed class Measurement : ISentryJsonSerializable
{
	public object Value { get; }

	public MeasurementUnit Unit { get; }

	private Measurement(object value, MeasurementUnit unit)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static Measurement FromJson(JsonElement json)
	{
		return null;
	}
}
