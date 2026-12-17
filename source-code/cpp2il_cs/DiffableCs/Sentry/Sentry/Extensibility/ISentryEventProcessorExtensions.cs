namespace Sentry.Extensibility;

[Extension]
internal static class ISentryEventProcessorExtensions
{

	[Extension]
	[NullableContext(1)]
	internal static SentryEvent DoProcessEvent(ISentryEventProcessor processor, SentryEvent event, SentryHint hint) { }

}

