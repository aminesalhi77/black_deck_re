namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryClient : ISentryClient, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Exception, Type> <>9__21_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal Type <DoSendEvent>b__21_0(Exception e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public Exception exception; //Field offset: 0x10
		[Nullable(0)]
		public SentryClient <>4__this; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		[NullableContext(0)]
		internal bool <ApplyExceptionFilters>b__0(IExceptionFilter f) { }

		[NullableContext(0)]
		internal bool <ApplyExceptionFilters>b__1(Exception e) { }

	}

	private readonly SentryOptions _options; //Field offset: 0x10
	private readonly ISessionManager _sessionManager; //Field offset: 0x18
	private readonly RandomValuesFactory _randomValuesFactory; //Field offset: 0x20
	private readonly Enricher _enricher; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IBackgroundWorker <Worker>k__BackingField; //Field offset: 0x30

	public override bool IsEnabled
	{
		 get { } //Length: 8
	}

	internal SentryOptions Options
	{
		internal get { } //Length: 8
	}

	internal IBackgroundWorker Worker
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[NullableContext(2)]
	internal SentryClient(SentryOptions options, IBackgroundWorker worker = null, RandomValuesFactory randomValuesFactory = null, ISessionManager sessionManager = null) { }

	[NullableContext(2)]
	private IReadOnlyCollection<Exception> ApplyExceptionFilters(Exception exception) { }

	[NullableContext(2)]
	private SentryEvent BeforeSend(SentryEvent event, SentryHint hint) { }

	private SentryTransaction BeforeSendTransaction(SentryTransaction transaction, SentryHint hint) { }

	public override bool CaptureEnvelope(Envelope envelope) { }

	[NullableContext(2)]
	public override SentryId CaptureEvent(SentryEvent event, Scope scope = null, SentryHint hint = null) { }

	public override void CaptureSession(SessionUpdate sessionUpdate) { }

	public override void CaptureTransaction(SentryTransaction transaction) { }

	[NullableContext(2)]
	public override void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	public override void Dispose() { }

	[NullableContext(2)]
	private SentryId DoSendEvent(SentryEvent event, SentryHint hint, Scope scope) { }

	public override Task FlushAsync(TimeSpan timeout) { }

	public override bool get_IsEnabled() { }

	internal SentryOptions get_Options() { }

	[CompilerGenerated]
	internal IBackgroundWorker get_Worker() { }

}

