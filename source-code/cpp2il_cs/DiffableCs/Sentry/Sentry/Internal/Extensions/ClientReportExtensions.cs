namespace Sentry.Internal.Extensions;

[Extension]
internal static class ClientReportExtensions
{

	[Extension]
	[NullableContext(1)]
	public static void RecordDiscardedEvents(IClientReportRecorder recorder, DiscardReason reason, Envelope envelope) { }

}

