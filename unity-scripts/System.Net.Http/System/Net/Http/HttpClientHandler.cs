using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http;

public class HttpClientHandler : HttpMessageHandler
{
	private readonly IMonoHttpClientHandler _delegatingHandler;

	private ClientCertificateOption _clientCertificateOptions;

	public virtual bool SupportsAutomaticDecompression => false;

	public ClientCertificateOption ClientCertificateOptions
	{
		get
		{
			return ClientCertificateOption.Manual;
		}
		set
		{
		}
	}

	public X509CertificateCollection ClientCertificates => null;

	public DecompressionMethods AutomaticDecompression
	{
		set
		{
		}
	}

	public IWebProxy Proxy
	{
		set
		{
		}
	}

	private static IMonoHttpClientHandler CreateDefaultHandler()
	{
		return null;
	}

	public HttpClientHandler()
	{
	}

	internal HttpClientHandler(IMonoHttpClientHandler handler)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	private void ThrowForModifiedManagedSslOptionsIfStarted()
	{
	}

	internal void SetWebRequestTimeout(TimeSpan timeout)
	{
	}

	protected internal override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}
}
