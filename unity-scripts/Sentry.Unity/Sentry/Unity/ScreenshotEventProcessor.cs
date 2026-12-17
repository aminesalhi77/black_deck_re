using Sentry.Extensibility;

namespace Sentry.Unity;

public class ScreenshotEventProcessor : ISentryEventProcessorWithHint, ISentryEventProcessor
{
	private readonly SentryUnityOptions _options;

	public ScreenshotEventProcessor(SentryUnityOptions sentryOptions)
	{
	}

	public SentryEvent Process(SentryEvent @event)
	{
		return null;
	}

	public SentryEvent Process(SentryEvent @event, SentryHint hint)
	{
		return null;
	}

	internal static int GetTargetResolution(ScreenshotQuality quality)
	{
		return 0;
	}

	internal byte[] CaptureScreenshot(int width, int height)
	{
		return null;
	}
}
