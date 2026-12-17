namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
public class AuthInterceptorContext
{
	private readonly string serviceUrl; //Field offset: 0x10
	private readonly string methodName; //Field offset: 0x18
	private readonly CancellationToken cancellationToken; //Field offset: 0x20

	public AuthInterceptorContext(string serviceUrl, string methodName, CancellationToken cancellationToken) { }

}

