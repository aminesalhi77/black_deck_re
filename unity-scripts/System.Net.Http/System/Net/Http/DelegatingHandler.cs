using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http;

public abstract class DelegatingHandler : HttpMessageHandler
{
	private bool disposed;

	private HttpMessageHandler handler;

	public HttpMessageHandler InnerHandler
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected DelegatingHandler(HttpMessageHandler innerHandler)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	protected internal override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}
}
