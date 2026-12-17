namespace System.Net.Http.Headers;

public sealed class HttpRequestHeaders : HttpHeaders
{
	private bool? expectContinue;

	public AuthenticationHeaderValue Authorization
	{
		set
		{
		}
	}

	public HttpHeaderValueCollection<string> Connection => null;

	public bool? ConnectionClose => null;

	public bool? ExpectContinue => null;

	public string Host => null;

	public HttpHeaderValueCollection<TransferCodingHeaderValue> TransferEncoding => null;

	public bool? TransferEncodingChunked => null;

	internal HttpRequestHeaders()
	{
	}

	internal void AddHeaders(HttpRequestHeaders headers)
	{
	}
}
