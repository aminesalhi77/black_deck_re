namespace Sentry.Unity.Integrations;

internal class UnitySocketExceptionFilter : IExceptionFilter
{
	[Nullable(1)]
	internal const string Message = "The requested address is not valid in this context"; //Field offset: 0x0

	public UnitySocketExceptionFilter() { }

	[NullableContext(1)]
	public override bool Filter(Exception ex) { }

}

