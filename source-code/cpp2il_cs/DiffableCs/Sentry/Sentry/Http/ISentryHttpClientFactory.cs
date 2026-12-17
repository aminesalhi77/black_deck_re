namespace Sentry.Http;

[NullableContext(1)]
public interface ISentryHttpClientFactory
{

	public HttpClient Create(SentryOptions options) { }

}

