namespace Sentry.Unity;

[NullableContext(1)]
internal interface IEventCapture
{

	public SentryId Capture(SentryEvent sentryEvent) { }

}

