namespace Sentry.Unity.Integrations;

internal class UnityBadGatewayExceptionFilter : IExceptionFilter
{
	[Nullable(1)]
	internal const string Message = "Error: HTTP/1.1 502 Bad Gateway"; //Field offset: 0x0

	public UnityBadGatewayExceptionFilter() { }

	[NullableContext(1)]
	public override bool Filter(Exception ex) { }

}

