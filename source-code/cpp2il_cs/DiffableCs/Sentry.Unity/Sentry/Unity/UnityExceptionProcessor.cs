namespace Sentry.Unity;

public class UnityExceptionProcessor : ISentryEventExceptionProcessor
{

	public UnityExceptionProcessor() { }

	[NullableContext(1)]
	public override void Process(Exception exception, SentryEvent sentryEvent) { }

}

