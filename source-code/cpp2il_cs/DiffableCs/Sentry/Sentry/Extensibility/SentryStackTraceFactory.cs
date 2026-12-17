namespace Sentry.Extensibility;

public sealed class SentryStackTraceFactory : ISentryStackTraceFactory
{
	[Nullable(1)]
	private readonly SentryOptions _options; //Field offset: 0x10

	[NullableContext(1)]
	public SentryStackTraceFactory(SentryOptions options) { }

	[NullableContext(2)]
	public override SentryStackTrace Create(Exception exception = null) { }

}

