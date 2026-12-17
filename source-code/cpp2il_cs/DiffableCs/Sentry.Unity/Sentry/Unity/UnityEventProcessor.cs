namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class UnityEventProcessor : ISentryEventProcessor, ISentryTransactionProcessor
{
	private readonly SentryUnityOptions _sentryOptions; //Field offset: 0x10

	public UnityEventProcessor(SentryUnityOptions sentryOptions) { }

	private void PopulateDevice(Device device) { }

	private void PopulateSdkIntegrations(SdkVersion sdkVersion) { }

	public override SentryTransaction Process(SentryTransaction transaction) { }

	public override SentryEvent Process(SentryEvent event) { }

	private void SetEventContext(IEventLike sentryEvent) { }

}

