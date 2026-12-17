using Sentry.Infrastructure;

namespace Sentry.Internal;

internal class ClientReportRecorder : IClientReportRecorder
{
	private readonly SentryOptions _options;

	private readonly ISystemClock _clock;

	private readonly ThreadsafeCounterDictionary<DiscardReasonWithCategory> _discardedEvents;

	public ClientReportRecorder(SentryOptions options, ISystemClock? clock = null)
	{
	}

	public void RecordDiscardedEvent(DiscardReason reason, DataCategory category, int quantity = 1)
	{
	}

	public ClientReport? GenerateClientReport()
	{
		return null;
	}

	public void Load(ClientReport clientReport)
	{
	}
}
