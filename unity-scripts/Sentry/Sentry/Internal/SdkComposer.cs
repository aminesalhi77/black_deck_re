using Sentry.Extensibility;

namespace Sentry.Internal;

internal class SdkComposer
{
	private readonly SentryOptions _options;

	public SdkComposer(SentryOptions options)
	{
	}

	private ITransport CreateTransport()
	{
		return null;
	}

	public IBackgroundWorker CreateBackgroundWorker()
	{
		return null;
	}
}
