namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class MainSentryEventProcessor : ISentryEventProcessor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IDictionary<String, String> cultureInfoMapped; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		[NullableContext(0)]
		internal bool <Process>b__0(KeyValuePair<String, String> p) { }

	}

	private readonly Enricher _enricher; //Field offset: 0x10
	private readonly SentryOptions _options; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<ISentryStackTraceFactory> <SentryStackTraceFactoryAccessor>k__BackingField; //Field offset: 0x20

	[Nullable(2)]
	internal string Distribution
	{
		[NullableContext(2)]
		internal get { } //Length: 28
	}

	[Nullable(2)]
	internal string Release
	{
		[NullableContext(2)]
		internal get { } //Length: 32
	}

	internal Func<ISentryStackTraceFactory> SentryStackTraceFactoryAccessor
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public MainSentryEventProcessor(SentryOptions options, Func<ISentryStackTraceFactory> sentryStackTraceFactoryAccessor) { }

	private static void AddMemoryInfo(SentryContexts contexts) { }

	private static void AddThreadPoolInfo(SentryContexts contexts) { }

	private static IDictionary<String, String> CultureInfoToDictionary(CultureInfo cultureInfo) { }

	[NullableContext(2)]
	internal string get_Distribution() { }

	[NullableContext(2)]
	internal string get_Release() { }

	[CompilerGenerated]
	internal Func<ISentryStackTraceFactory> get_SentryStackTraceFactoryAccessor() { }

	public override SentryEvent Process(SentryEvent event) { }

}

