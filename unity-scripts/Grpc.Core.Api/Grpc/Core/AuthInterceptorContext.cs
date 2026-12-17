using System.Threading;

namespace Grpc.Core;

public class AuthInterceptorContext
{
	private readonly string serviceUrl;

	private readonly string methodName;

	private readonly CancellationToken cancellationToken;

	public AuthInterceptorContext(string serviceUrl, string methodName, CancellationToken cancellationToken)
	{
	}
}
