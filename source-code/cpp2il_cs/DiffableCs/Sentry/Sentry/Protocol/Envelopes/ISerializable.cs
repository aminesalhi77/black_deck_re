namespace Sentry.Protocol.Envelopes;

[NullableContext(1)]
public interface ISerializable
{

	public void Serialize(Stream stream, IDiagnosticLogger logger) { }

	public Task SerializeAsync(Stream stream, IDiagnosticLogger logger, CancellationToken cancellationToken = null) { }

}

