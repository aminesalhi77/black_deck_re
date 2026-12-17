using Sentry.Extensibility;
using Sentry.Protocol;

namespace Sentry.Unity;

internal class UnityEventProcessor : ISentryEventProcessor, ISentryTransactionProcessor
{
	private readonly SentryUnityOptions _sentryOptions;

	public UnityEventProcessor(SentryUnityOptions sentryOptions)
	{
	}

	public SentryTransaction Process(SentryTransaction transaction)
	{
		return null;
	}

	public SentryEvent Process(SentryEvent @event)
	{
		return null;
	}

	private void SetEventContext(IEventLike sentryEvent)
	{
	}

	private void PopulateDevice(Device device)
	{
	}

	private void PopulateSdkIntegrations(SdkVersion sdkVersion)
	{
	}
}
