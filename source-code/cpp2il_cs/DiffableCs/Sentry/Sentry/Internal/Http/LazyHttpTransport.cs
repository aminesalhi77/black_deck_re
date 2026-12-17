namespace Sentry.Internal.Http;

[Nullable(0)]
[NullableContext(1)]
internal class LazyHttpTransport : ITransport
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public SentryOptions options; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal HttpTransport <.ctor>b__0() { }

	}

	private readonly Lazy<HttpTransport> _httpTransport; //Field offset: 0x10

	public LazyHttpTransport(SentryOptions options) { }

	public override Task SendEnvelopeAsync(Envelope envelope, CancellationToken cancellationToken = null) { }

}

