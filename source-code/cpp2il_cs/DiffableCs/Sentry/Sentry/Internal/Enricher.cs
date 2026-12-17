namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class Enricher
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Runtime> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Runtime <.ctor>b__3_0() { }

	}

	private readonly SentryOptions _options; //Field offset: 0x10
	private readonly Lazy<Runtime> _runtimeLazy; //Field offset: 0x18

	public Enricher(SentryOptions options) { }

	public void Apply(IEventLike eventLike) { }

}

