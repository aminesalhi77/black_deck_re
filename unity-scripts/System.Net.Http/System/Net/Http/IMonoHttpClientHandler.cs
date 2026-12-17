using System.Net.Security;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http;

internal interface IMonoHttpClientHandler : IDisposable
{
	bool SupportsAutomaticDecompression { get; }

	SslClientAuthenticationOptions SslOptions { get; set; }

	DecompressionMethods AutomaticDecompression { set; }

	IWebProxy Proxy { set; }

	Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken);

	void SetWebRequestTimeout(TimeSpan timeout);
}
