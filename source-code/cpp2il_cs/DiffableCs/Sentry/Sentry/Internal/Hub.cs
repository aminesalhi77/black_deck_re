namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class Hub : IHub, ISentryClient, ISentryScopeManager, IDisposable
{
	[CompilerGenerated]
	private struct <FlushAsync>d__58 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Hub <>4__this; //Field offset: 0x20
		public TimeSpan timeout; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly object _sessionPauseLock; //Field offset: 0x10
	private readonly ISystemClock _clock; //Field offset: 0x18
	private readonly ISessionManager _sessionManager; //Field offset: 0x20
	private readonly SentryOptions _options; //Field offset: 0x28
	private readonly RandomValuesFactory _randomValuesFactory; //Field offset: 0x30
	private int _isPersistedSessionRecovered; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ConditionalWeakTable<Exception, ISpan> <ExceptionToSpanMap>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IInternalScopeManager <ScopeManager>k__BackingField; //Field offset: 0x48
	private int _isEnabled; //Field offset: 0x50

	private ISentryClient CurrentClient
	{
		private get { } //Length: 180
	}

	private Scope CurrentScope
	{
		private get { } //Length: 172
	}

	internal ConditionalWeakTable<Exception, ISpan> ExceptionToSpanMap
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public override bool IsEnabled
	{
		 get { } //Length: 16
	}

	internal SentryOptions Options
	{
		internal get { } //Length: 8
	}

	internal IInternalScopeManager ScopeManager
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[NullableContext(2)]
	internal Hub(SentryOptions options, ISentryClient client = null, ISessionManager sessionManager = null, ISystemClock clock = null, IInternalScopeManager scopeManager = null, RandomValuesFactory randomValuesFactory = null) { }

	private void AddBreadcrumbForException(SentryEvent evt, Scope scope) { }

	private void ApplyTraceContextToEvent(SentryEvent evt, SentryPropagationContext propagationContext) { }

	private void ApplyTraceContextToEvent(SentryEvent evt, ISpan span) { }

	private SentryId CaptureEvent(SentryEvent evt, SentryHint hint, Scope scope) { }

	[NullableContext(2)]
	public override SentryId CaptureEvent(SentryEvent evt, Scope scope = null, SentryHint hint = null) { }

	public override void CaptureSession(SessionUpdate sessionUpdate) { }

	[NullableContext(2)]
	public override void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	public override void CaptureTransaction(SentryTransaction transaction) { }

	public override void ConfigureScope(Action<Scope> configureScope) { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<FlushAsync>d__58))]
	public override Task FlushAsync(TimeSpan timeout) { }

	private ISentryClient get_CurrentClient() { }

	private Scope get_CurrentScope() { }

	[CompilerGenerated]
	internal ConditionalWeakTable<Exception, ISpan> get_ExceptionToSpanMap() { }

	public override bool get_IsEnabled() { }

	internal SentryOptions get_Options() { }

	[CompilerGenerated]
	internal IInternalScopeManager get_ScopeManager() { }

	private ISpan GetLinkedSpan(SentryEvent evt) { }

	[NullableContext(2)]
	public override ISpan GetSpan() { }

	public override void PauseSession() { }

	public override IDisposable PushScope() { }

	public override void ResumeSession() { }

	public override void StartSession() { }

	internal ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext, DynamicSamplingContext dynamicSamplingContext) { }

	public override ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext) { }

}

