namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class WebBackgroundWorker : IBackgroundWorker
{
	private readonly SentryMonoBehaviour _behaviour; //Field offset: 0x10
	private readonly UnityWebRequestTransport _transport; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <QueuedItems>k__BackingField; //Field offset: 0x20

	public override int QueuedItems
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WebBackgroundWorker(SentryUnityOptions options, SentryMonoBehaviour behaviour) { }

	public override bool EnqueueEnvelope(Envelope envelope) { }

	public override Task FlushAsync(TimeSpan timeout) { }

	[CompilerGenerated]
	public override int get_QueuedItems() { }

}

