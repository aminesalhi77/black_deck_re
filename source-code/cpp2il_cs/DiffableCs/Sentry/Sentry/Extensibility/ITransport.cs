namespace Sentry.Extensibility;

[NullableContext(1)]
public interface ITransport
{

	public Task SendEnvelopeAsync(Envelope envelope, CancellationToken cancellationToken = null) { }

}

