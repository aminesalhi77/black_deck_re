namespace Sentry.Internal;

[NullableContext(1)]
internal interface IClientReportRecorder
{

	[NullableContext(2)]
	public ClientReport GenerateClientReport() { }

	public void Load(ClientReport report) { }

	public void RecordDiscardedEvent(DiscardReason reason, DataCategory category, int quantity = 1) { }

}

