namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class SdkComposer
{
	private readonly SentryOptions _options; //Field offset: 0x10

	public SdkComposer(SentryOptions options) { }

	public IBackgroundWorker CreateBackgroundWorker() { }

	private ITransport CreateTransport() { }

}

