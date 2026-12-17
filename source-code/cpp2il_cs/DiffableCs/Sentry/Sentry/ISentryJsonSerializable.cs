namespace Sentry;

[NullableContext(1)]
public interface ISentryJsonSerializable
{

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

