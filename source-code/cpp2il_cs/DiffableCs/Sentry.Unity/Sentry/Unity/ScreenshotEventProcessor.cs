namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public class ScreenshotEventProcessor : ISentryEventProcessorWithHint, ISentryEventProcessor
{
	private readonly SentryUnityOptions _options; //Field offset: 0x10

	public ScreenshotEventProcessor(SentryUnityOptions sentryOptions) { }

	internal Byte[] CaptureScreenshot(int width, int height) { }

	internal static int GetTargetResolution(ScreenshotQuality quality) { }

	public override SentryEvent Process(SentryEvent event) { }

	public override SentryEvent Process(SentryEvent event, SentryHint hint) { }

}

