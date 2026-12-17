namespace System.Net.Http.Headers;

public sealed class HttpResponseHeaders : HttpHeaders
{
	public RetryConditionHeaderValue RetryAfter => null;

	internal HttpResponseHeaders()
	{
	}
}
