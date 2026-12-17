namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryOptions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
		public static Func<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>, ISentryEventProcessor> <>9__342_9; //Field offset: 0x8
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
		public static Func<ValueTuple`2<Type, Lazy`1<ISentryEventExceptionProcessor>>, ISentryEventExceptionProcessor> <>9__342_12; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<IList`1<StringOrRegex>> <>9__342_13; //Field offset: 0x18
		[Nullable(0)]
		public static Func<Func`1<IEnumerable`1<ISentryEventProcessor>>, IEnumerable`1<ISentryEventProcessor>> <>9__365_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<Func`1<IEnumerable`1<ISentryTransactionProcessor>>, IEnumerable`1<ISentryTransactionProcessor>> <>9__366_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<Func`1<IEnumerable`1<ISentryEventExceptionProcessor>>, IEnumerable`1<ISentryEventExceptionProcessor>> <>9__367_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ISentryEventExceptionProcessor <.ctor>b__342_12(ValueTuple<Type, Lazy`1<ISentryEventExceptionProcessor>> x) { }

		internal IList<StringOrRegex> <.ctor>b__342_13() { }

		[NullableContext(0)]
		internal ISentryEventProcessor <.ctor>b__342_9(ValueTuple<Type, Lazy`1<ISentryEventProcessor>> x) { }

		[NullableContext(0)]
		internal IEnumerable<ISentryEventProcessor> <GetAllEventProcessors>b__365_0(Func<IEnumerable`1<ISentryEventProcessor>> p) { }

		[NullableContext(0)]
		internal IEnumerable<ISentryEventExceptionProcessor> <GetAllExceptionProcessors>b__367_0(Func<IEnumerable`1<ISentryEventExceptionProcessor>> p) { }

		[NullableContext(0)]
		internal IEnumerable<ISentryTransactionProcessor> <GetAllTransactionProcessors>b__366_0(Func<IEnumerable`1<ISentryTransactionProcessor>> p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__344
	{
		[Nullable(0)]
		public static readonly <>c__344<TIntegration> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<ISdkIntegration> <>9__344_0; //Field offset: 0x0

		private static <>c__344`1() { }

		public <>c__344`1() { }

		internal bool <RemoveIntegration>b__344_0(ISdkIntegration integration) { }

	}

	[CompilerGenerated]
	private sealed class <>c__346
	{
		[Nullable(0)]
		public static readonly <>c__346<TFilter> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IExceptionFilter> <>9__346_0; //Field offset: 0x0

		private static <>c__346`1() { }

		public <>c__346`1() { }

		internal bool <RemoveExceptionFilter>b__346_0(IExceptionFilter filter) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass354_0
	{
		[Nullable(0)]
		public ISentryEventExceptionProcessor processor; //Field offset: 0x10

		public <>c__DisplayClass354_0() { }

		internal ISentryEventExceptionProcessor <AddExceptionProcessor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass356_0
	{
		[Nullable(0)]
		public ISentryEventProcessor processor; //Field offset: 0x10

		public <>c__DisplayClass356_0() { }

		internal ISentryEventProcessor <AddEventProcessor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass369_0
	{
		[Nullable(0)]
		public IHasTags hasTags; //Field offset: 0x10
		[Nullable(0)]
		public Func<KeyValuePair`2<String, String>, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass369_0() { }

		[NullableContext(0)]
		internal bool <ApplyDefaultTags>b__0(KeyValuePair<String, String> t) { }

	}

	[CompilerGenerated]
	private sealed class <get_Integrations>d__62 : IEnumerable<ISdkIntegration>, IEnumerable, IEnumerator<ISdkIntegration>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ISdkIntegration <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public SentryOptions <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<ISdkIntegration> <>7__wrap1; //Field offset: 0x30

		private override ISdkIntegration System.Collections.Generic.IEnumerator<Sentry.Integrations.ISdkIntegration>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <get_Integrations>d__62(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ISdkIntegration> System.Collections.Generic.IEnumerable<Sentry.Integrations.ISdkIntegration>.GetEnumerator() { }

		[DebuggerHidden]
		private override ISdkIntegration System.Collections.Generic.IEnumerator<Sentry.Integrations.ISdkIntegration>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Flags]
	[NullableContext(0)]
	public enum DefaultIntegrations
	{
		AutoSessionTrackingIntegration = 1,
		AppDomainUnhandledExceptionIntegration = 2,
		AppDomainProcessExitIntegration = 4,
		UnobservedTaskExceptionIntegration = 8,
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> _defaultTags; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private IScopeStackContainer <ScopeStackContainer>k__BackingField; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private readonly Lazy<String> _lazyInstallationId; //Field offset: 0x20
	private Nullable<Boolean> _isGlobalModeEnabled; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private IScopeObserver <ScopeObserver>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <EnableScopeSync>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private ITransport <Transport>k__BackingField; //Field offset: 0x40
	private Lazy<IClientReportRecorder> _clientReportRecorder; //Field offset: 0x48
	private Lazy<ISentryStackTraceFactory> _sentryStackTraceFactory; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <SentryVersion>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
	private List<ValueTuple`2<Type, Lazy`1<ISentryEventExceptionProcessor>>> <ExceptionProcessors>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<ISentryTransactionProcessor> <TransactionProcessors>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
	private List<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>> <EventProcessors>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private List<Func`1<IEnumerable`1<ISentryEventProcessor>>> <EventProcessorsProviders>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private List<Func`1<IEnumerable`1<ISentryTransactionProcessor>>> <TransactionProcessorsProviders>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private List<Func`1<IEnumerable`1<ISentryEventExceptionProcessor>>> <ExceptionProcessorsProviders>k__BackingField; //Field offset: 0x88
	private DefaultIntegrations _defaultIntegrations; //Field offset: 0x90
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<IExceptionFilter> <ExceptionFilters>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private IList<StringOrRegex> <TagFilters>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[Nullable(2)]
	private IBackgroundWorker <BackgroundWorker>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Nullable(2)]
	private ISentryHttpClientFactory <SentryHttpClientFactory>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ISentryScopeStateProcessor <SentryScopeStateProcessor>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<StringOrRegex> <InAppExclude>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<StringOrRegex> <InAppInclude>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private bool <SendDefaultPii>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private bool <IsEnvironmentUser>k__BackingField; //Field offset: 0xD1
	[CompilerGenerated]
	[Nullable(2)]
	private string <ServerName>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private bool <AttachStacktrace>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private int <MaxBreadcrumbs>k__BackingField; //Field offset: 0xE4
	private Nullable<Single> _sampleRate; //Field offset: 0xE8
	[CompilerGenerated]
	[Nullable(2)]
	private string <Release>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[Nullable(2)]
	private string <Distribution>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[Nullable(2)]
	private string <Environment>k__BackingField; //Field offset: 0x100
	[Nullable(2)]
	private string _dsn; //Field offset: 0x108
	[Nullable(2)]
	internal Dsn _parsedDsn; //Field offset: 0x110
	private readonly Lazy<String> _sentryBaseUrl; //Field offset: 0x118
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	private Func<SentryEvent, SentryHint, SentryEvent> _beforeSend; //Field offset: 0x120
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	private Func<SentryTransaction, SentryHint, SentryTransaction> _beforeSendTransaction; //Field offset: 0x128
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	private Func<Breadcrumb, SentryHint, Breadcrumb> _beforeBreadcrumb; //Field offset: 0x130
	private int _maxQueueItems; //Field offset: 0x138
	private int _maxCacheItems; //Field offset: 0x13C
	[CompilerGenerated]
	private TimeSpan <ShutdownTimeout>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private TimeSpan <FlushTimeout>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private DecompressionMethods <DecompressionMethods>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private CompressionLevel <RequestBodyCompressionLevel>k__BackingField; //Field offset: 0x154
	[CompilerGenerated]
	private bool <RequestBodyCompressionBuffered>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private bool <SendClientReports>k__BackingField; //Field offset: 0x159
	[CompilerGenerated]
	[Nullable(2)]
	private IWebProxy <HttpProxy>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Func<HttpMessageHandler> <CreateHttpMessageHandler>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<HttpClient> <ConfigureClient>k__BackingField; //Field offset: 0x170
	private bool _debug; //Field offset: 0x178
	[CompilerGenerated]
	private SentryLevel <DiagnosticLevel>k__BackingField; //Field offset: 0x17A
	[Nullable(2)]
	private IDiagnosticLogger _diagnosticLogger; //Field offset: 0x180
	[CompilerGenerated]
	private ReportAssembliesMode <ReportAssembliesMode>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private DeduplicateMode <DeduplicateMode>k__BackingField; //Field offset: 0x18C
	[CompilerGenerated]
	[Nullable(2)]
	private string <CacheDirectoryPath>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private bool <CaptureFailedRequests>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private IList<HttpStatusCodeRange> <FailedRequestStatusCodes>k__BackingField; //Field offset: 0x1A0
	private Lazy<IList`1<StringOrRegex>> _failedRequestTargets; //Field offset: 0x1A8
	[Nullable(2)]
	private IFileSystem _fileSystem; //Field offset: 0x1B0
	[CompilerGenerated]
	private bool <DisableFileWrite>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private TimeSpan <InitCacheFlushTimeout>k__BackingField; //Field offset: 0x1C0
	private Nullable<Double> _tracesSampleRate; //Field offset: 0x1C8
	private Nullable<Double> _profilesSampleRate; //Field offset: 0x1D8
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Func<TransactionSamplingContext, Nullable`1<Double>> <TracesSampler>k__BackingField; //Field offset: 0x1E8
	private IList<StringOrRegex> _tracePropagationTargets; //Field offset: 0x1F0
	[CompilerGenerated]
	[Nullable(2)]
	private ITransactionProfilerFactory <TransactionProfilerFactory>k__BackingField; //Field offset: 0x1F8
	private Nullable<StackTraceMode> _stackTraceMode; //Field offset: 0x200
	private readonly List<ISdkIntegration> _integrations; //Field offset: 0x208
	[CompilerGenerated]
	private long <MaxAttachmentSize>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private StartupTimeDetectionMode <DetectStartupTime>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private TimeSpan <AutoSessionTrackingInterval>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private bool <AutoSessionTracking>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private bool <UseAsyncFileIO>k__BackingField; //Field offset: 0x229
	[CompilerGenerated]
	[Nullable(2)]
	private Func<Boolean> <CrashedLastRun>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	[Nullable(2)]
	private INetworkStatusListener <NetworkStatusListener>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	private Func<String, PEReader> <AssemblyReader>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private string <SpotlightUrl>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private bool <EnableSpotlight>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private SettingLocator <SettingLocator>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private bool <InitNativeSdks>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private List<Action`1<IHub>> <PostInitCallbacks>k__BackingField; //Field offset: 0x268

	[CLSCompliant(False)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	public Func<String, PEReader> AssemblyReader
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool AttachStacktrace
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool AutoSessionTracking
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public TimeSpan AutoSessionTrackingInterval
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public IBackgroundWorker BackgroundWorker
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	internal Func<Breadcrumb, SentryHint, Breadcrumb> BeforeBreadcrumbInternal
	{
		internal get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	internal Func<SentryEvent, SentryHint, SentryEvent> BeforeSendInternal
	{
		internal get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	internal Func<SentryTransaction, SentryHint, SentryTransaction> BeforeSendTransactionInternal
	{
		internal get { } //Length: 8
	}

	[Nullable(2)]
	public string CacheDirectoryPath
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 16
	}

	public bool CaptureFailedRequests
	{
		[CompilerGenerated]
		 set { } //Length: 12
	}

	internal IClientReportRecorder ClientReportRecorder
	{
		internal get { } //Length: 80
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<HttpClient> ConfigureClient
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public Func<Boolean> CrashedLastRun
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 16
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<HttpMessageHandler> CreateHttpMessageHandler
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool Debug
	{
		 get { } //Length: 24
		 set { } //Length: 36
	}

	public DecompressionMethods DecompressionMethods
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DeduplicateMode DeduplicateMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<String, String> DefaultTags
	{
		 get { } //Length: 132
	}

	public StartupTimeDetectionMode DetectStartupTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryLevel DiagnosticLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public IDiagnosticLogger DiagnosticLogger
	{
		[NullableContext(2)]
		 get { } //Length: 56
		[NullableContext(2)]
		 set { } //Length: 220
	}

	public bool DisableFileWrite
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[Nullable(2)]
	public string Distribution
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public string Dsn
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		 set { } //Length: 40
	}

	public bool EnableScopeSync
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool EnableSpotlight
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public string Environment
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 16
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
	internal List<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>> EventProcessors
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal List<Func`1<IEnumerable`1<ISentryEventProcessor>>> EventProcessorsProviders
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<IExceptionFilter> ExceptionFilters
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
	internal List<ValueTuple`2<Type, Lazy`1<ISentryEventExceptionProcessor>>> ExceptionProcessors
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal List<Func`1<IEnumerable`1<ISentryEventExceptionProcessor>>> ExceptionProcessorsProviders
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public IList<HttpStatusCodeRange> FailedRequestStatusCodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	internal IFileSystem FileSystem
	{
		internal get { } //Length: 168
	}

	[Nullable(2)]
	public IWebProxy HttpProxy
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<StringOrRegex> InAppExclude
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<StringOrRegex> InAppInclude
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public TimeSpan InitCacheFlushTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool InitNativeSdks
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[Nullable(2)]
	internal string InstallationId
	{
		[NullableContext(2)]
		internal get { } //Length: 80
	}

	internal IEnumerable<ISdkIntegration> Integrations
	{
		[IteratorStateMachine(typeof(<get_Integrations>d__62))]
		internal get { } //Length: 124
	}

	public bool IsEnvironmentUser
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool IsGlobalModeEnabled
	{
		 get { } //Length: 196
		 set { } //Length: 104
	}

	internal bool IsPerformanceMonitoringEnabled
	{
		internal get { } //Length: 112
	}

	internal bool IsProfilingEnabled
	{
		internal get { } //Length: 116
	}

	public long MaxAttachmentSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int MaxBreadcrumbs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int MaxCacheItems
	{
		 get { } //Length: 8
		 set { } //Length: 164
	}

	public int MaxQueueItems
	{
		 get { } //Length: 8
		 set { } //Length: 164
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Nullable(2)]
	public INetworkStatusListener NetworkStatusListener
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 16
	}

	internal Dsn ParsedDsn
	{
		internal get { } //Length: 68
	}

	internal List<Action`1<IHub>> PostInitCallbacks
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public Nullable<Double> ProfilesSampleRate
	{
		 get { } //Length: 12
	}

	[Nullable(2)]
	public string Release
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public ReportAssembliesMode ReportAssembliesMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool RequestBodyCompressionBuffered
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CompressionLevel RequestBodyCompressionLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Single> SampleRate
	{
		 get { } //Length: 8
		 set { } //Length: 232
	}

	[Nullable(2)]
	public IScopeObserver ScopeObserver
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[Nullable(2)]
	internal IScopeStackContainer ScopeStackContainer
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
	}

	public bool SendClientReports
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool SendDefaultPii
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[Nullable(2)]
	internal ISentryHttpClientFactory SentryHttpClientFactory
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
	}

	public ISentryScopeStateProcessor SentryScopeStateProcessor
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal ISentryStackTraceFactory SentryStackTraceFactory
	{
		internal get { } //Length: 80
	}

	internal int SentryVersion
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[Nullable(2)]
	public string ServerName
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	internal SettingLocator SettingLocator
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 16
	}

	public TimeSpan ShutdownTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string SpotlightUrl
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public StackTraceMode StackTraceMode
	{
		 get { } //Length: 560
		 set { } //Length: 104
	}

	public IList<StringOrRegex> TagFilters
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<TransactionSamplingContext, Nullable`1<Double>> TracesSampler
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Nullable<Double> TracesSampleRate
	{
		 get { } //Length: 12
		 set { } //Length: 252
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<ISentryTransactionProcessor> TransactionProcessors
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal List<Func`1<IEnumerable`1<ISentryTransactionProcessor>>> TransactionProcessorsProviders
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Nullable(2)]
	internal ITransactionProfilerFactory TransactionProfilerFactory
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
	}

	[Nullable(2)]
	public ITransport Transport
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public bool UseAsyncFileIO
	{
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public SentryOptions() { }

	[CompilerGenerated]
	[NullableContext(2)]
	private string <.ctor>b__342_0() { }

	[CompilerGenerated]
	private IClientReportRecorder <.ctor>b__342_1() { }

	[CompilerGenerated]
	private ISentryEventExceptionProcessor <.ctor>b__342_10() { }

	[CompilerGenerated]
	private IEnumerable<ISentryEventExceptionProcessor> <.ctor>b__342_11() { }

	[CompilerGenerated]
	private ISentryStackTraceFactory <.ctor>b__342_2() { }

	[CompilerGenerated]
	private string <.ctor>b__342_4() { }

	[CompilerGenerated]
	private IEnumerable<ISentryTransactionProcessor> <.ctor>b__342_5() { }

	[CompilerGenerated]
	private ISentryEventProcessor <.ctor>b__342_6() { }

	[CompilerGenerated]
	private ISentryEventProcessor <.ctor>b__342_7() { }

	[CompilerGenerated]
	private IEnumerable<ISentryEventProcessor> <.ctor>b__342_8() { }

	[CompilerGenerated]
	private ISentryStackTraceFactory <.ctor>g__SentryStackTraceFactoryAccessor|342_3() { }

	public void AddEventProcessor(ISentryEventProcessor processor) { }

	public void AddExceptionFilter(IExceptionFilter exceptionFilter) { }

	public void AddExceptionProcessor(ISentryEventExceptionProcessor processor) { }

	public void AddInAppExclude(string prefix) { }

	public void AddIntegration(ISdkIntegration integration) { }

	public void AddTransactionProcessor(ISentryTransactionProcessor processor) { }

	public void ApplyDefaultTags(IHasTags hasTags) { }

	[CompilerGenerated]
	public Func<String, PEReader> get_AssemblyReader() { }

	[CompilerGenerated]
	public bool get_AttachStacktrace() { }

	[CompilerGenerated]
	public bool get_AutoSessionTracking() { }

	[CompilerGenerated]
	public TimeSpan get_AutoSessionTrackingInterval() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public IBackgroundWorker get_BackgroundWorker() { }

	internal Func<Breadcrumb, SentryHint, Breadcrumb> get_BeforeBreadcrumbInternal() { }

	internal Func<SentryEvent, SentryHint, SentryEvent> get_BeforeSendInternal() { }

	internal Func<SentryTransaction, SentryHint, SentryTransaction> get_BeforeSendTransactionInternal() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_CacheDirectoryPath() { }

	internal IClientReportRecorder get_ClientReportRecorder() { }

	[CompilerGenerated]
	public Action<HttpClient> get_ConfigureClient() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public Func<Boolean> get_CrashedLastRun() { }

	[CompilerGenerated]
	public Func<HttpMessageHandler> get_CreateHttpMessageHandler() { }

	public bool get_Debug() { }

	[CompilerGenerated]
	public DecompressionMethods get_DecompressionMethods() { }

	[CompilerGenerated]
	public DeduplicateMode get_DeduplicateMode() { }

	public Dictionary<String, String> get_DefaultTags() { }

	[CompilerGenerated]
	public StartupTimeDetectionMode get_DetectStartupTime() { }

	[CompilerGenerated]
	public SentryLevel get_DiagnosticLevel() { }

	[NullableContext(2)]
	public IDiagnosticLogger get_DiagnosticLogger() { }

	[CompilerGenerated]
	public bool get_DisableFileWrite() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Distribution() { }

	[NullableContext(2)]
	public string get_Dsn() { }

	[CompilerGenerated]
	public bool get_EnableScopeSync() { }

	[CompilerGenerated]
	public bool get_EnableSpotlight() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Environment() { }

	[CompilerGenerated]
	internal List<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>> get_EventProcessors() { }

	[CompilerGenerated]
	internal List<Func`1<IEnumerable`1<ISentryEventProcessor>>> get_EventProcessorsProviders() { }

	[CompilerGenerated]
	internal List<IExceptionFilter> get_ExceptionFilters() { }

	[CompilerGenerated]
	internal List<ValueTuple`2<Type, Lazy`1<ISentryEventExceptionProcessor>>> get_ExceptionProcessors() { }

	[CompilerGenerated]
	internal List<Func`1<IEnumerable`1<ISentryEventExceptionProcessor>>> get_ExceptionProcessorsProviders() { }

	[CompilerGenerated]
	public IList<HttpStatusCodeRange> get_FailedRequestStatusCodes() { }

	internal IFileSystem get_FileSystem() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public IWebProxy get_HttpProxy() { }

	[CompilerGenerated]
	internal List<StringOrRegex> get_InAppExclude() { }

	[CompilerGenerated]
	internal List<StringOrRegex> get_InAppInclude() { }

	[CompilerGenerated]
	public TimeSpan get_InitCacheFlushTimeout() { }

	[CompilerGenerated]
	internal bool get_InitNativeSdks() { }

	[NullableContext(2)]
	internal string get_InstallationId() { }

	[IteratorStateMachine(typeof(<get_Integrations>d__62))]
	internal IEnumerable<ISdkIntegration> get_Integrations() { }

	[CompilerGenerated]
	public bool get_IsEnvironmentUser() { }

	public bool get_IsGlobalModeEnabled() { }

	internal bool get_IsPerformanceMonitoringEnabled() { }

	internal bool get_IsProfilingEnabled() { }

	[CompilerGenerated]
	public long get_MaxAttachmentSize() { }

	[CompilerGenerated]
	public int get_MaxBreadcrumbs() { }

	public int get_MaxCacheItems() { }

	public int get_MaxQueueItems() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public INetworkStatusListener get_NetworkStatusListener() { }

	internal Dsn get_ParsedDsn() { }

	[CompilerGenerated]
	internal List<Action`1<IHub>> get_PostInitCallbacks() { }

	public Nullable<Double> get_ProfilesSampleRate() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Release() { }

	[CompilerGenerated]
	public ReportAssembliesMode get_ReportAssembliesMode() { }

	[CompilerGenerated]
	public bool get_RequestBodyCompressionBuffered() { }

	[CompilerGenerated]
	public CompressionLevel get_RequestBodyCompressionLevel() { }

	public Nullable<Single> get_SampleRate() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public IScopeObserver get_ScopeObserver() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal IScopeStackContainer get_ScopeStackContainer() { }

	[CompilerGenerated]
	public bool get_SendClientReports() { }

	[CompilerGenerated]
	public bool get_SendDefaultPii() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ISentryHttpClientFactory get_SentryHttpClientFactory() { }

	[CompilerGenerated]
	public ISentryScopeStateProcessor get_SentryScopeStateProcessor() { }

	internal ISentryStackTraceFactory get_SentryStackTraceFactory() { }

	[CompilerGenerated]
	internal int get_SentryVersion() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_ServerName() { }

	[CompilerGenerated]
	internal SettingLocator get_SettingLocator() { }

	[CompilerGenerated]
	public TimeSpan get_ShutdownTimeout() { }

	[CompilerGenerated]
	public string get_SpotlightUrl() { }

	public StackTraceMode get_StackTraceMode() { }

	[CompilerGenerated]
	public IList<StringOrRegex> get_TagFilters() { }

	[CompilerGenerated]
	public Func<TransactionSamplingContext, Nullable`1<Double>> get_TracesSampler() { }

	public Nullable<Double> get_TracesSampleRate() { }

	[CompilerGenerated]
	internal List<ISentryTransactionProcessor> get_TransactionProcessors() { }

	[CompilerGenerated]
	internal List<Func`1<IEnumerable`1<ISentryTransactionProcessor>>> get_TransactionProcessorsProviders() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ITransactionProfilerFactory get_TransactionProfilerFactory() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public ITransport get_Transport() { }

	public IEnumerable<ISentryEventProcessor> GetAllEventProcessors() { }

	public IEnumerable<ISentryEventExceptionProcessor> GetAllExceptionProcessors() { }

	public IEnumerable<ISentryTransactionProcessor> GetAllTransactionProcessors() { }

	internal HttpClient GetHttpClient() { }

	[NullableContext(0)]
	public void RemoveExceptionFilter() { }

	[NullableContext(0)]
	public void RemoveIntegration() { }

	[CompilerGenerated]
	public void set_AttachStacktrace(bool value) { }

	[CompilerGenerated]
	public void set_AutoSessionTracking(bool value) { }

	[CompilerGenerated]
	public void set_AutoSessionTrackingInterval(TimeSpan value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_BackgroundWorker(IBackgroundWorker value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_CacheDirectoryPath(string value) { }

	[CompilerGenerated]
	public void set_CaptureFailedRequests(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_CrashedLastRun(Func<Boolean> value) { }

	public void set_Debug(bool value) { }

	[CompilerGenerated]
	public void set_DetectStartupTime(StartupTimeDetectionMode value) { }

	[CompilerGenerated]
	public void set_DiagnosticLevel(SentryLevel value) { }

	[NullableContext(2)]
	public void set_DiagnosticLogger(IDiagnosticLogger value) { }

	[CompilerGenerated]
	public void set_DisableFileWrite(bool value) { }

	[NullableContext(2)]
	public void set_Dsn(string value) { }

	[CompilerGenerated]
	public void set_EnableScopeSync(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Environment(string value) { }

	[CompilerGenerated]
	internal void set_EventProcessors(List<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>> value) { }

	[CompilerGenerated]
	internal void set_EventProcessorsProviders(List<Func`1<IEnumerable`1<ISentryEventProcessor>>> value) { }

	[CompilerGenerated]
	internal void set_ExceptionFilters(List<IExceptionFilter> value) { }

	[CompilerGenerated]
	internal void set_ExceptionProcessors(List<ValueTuple`2<Type, Lazy`1<ISentryEventExceptionProcessor>>> value) { }

	[CompilerGenerated]
	internal void set_ExceptionProcessorsProviders(List<Func`1<IEnumerable`1<ISentryEventExceptionProcessor>>> value) { }

	[CompilerGenerated]
	public void set_FailedRequestStatusCodes(IList<HttpStatusCodeRange> value) { }

	[CompilerGenerated]
	internal void set_InAppExclude(List<StringOrRegex> value) { }

	[CompilerGenerated]
	public void set_InitCacheFlushTimeout(TimeSpan value) { }

	[CompilerGenerated]
	public void set_IsEnvironmentUser(bool value) { }

	public void set_IsGlobalModeEnabled(bool value) { }

	[CompilerGenerated]
	public void set_MaxBreadcrumbs(int value) { }

	public void set_MaxCacheItems(int value) { }

	public void set_MaxQueueItems(int value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_NetworkStatusListener(INetworkStatusListener value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Release(string value) { }

	[CompilerGenerated]
	public void set_ReportAssembliesMode(ReportAssembliesMode value) { }

	[CompilerGenerated]
	public void set_RequestBodyCompressionLevel(CompressionLevel value) { }

	public void set_SampleRate(Nullable<Single> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_ScopeObserver(IScopeObserver value) { }

	[CompilerGenerated]
	public void set_SendDefaultPii(bool value) { }

	[CompilerGenerated]
	internal void set_SettingLocator(SettingLocator value) { }

	[CompilerGenerated]
	public void set_ShutdownTimeout(TimeSpan value) { }

	public void set_StackTraceMode(StackTraceMode value) { }

	public void set_TracesSampleRate(Nullable<Double> value) { }

	[CompilerGenerated]
	internal void set_TransactionProcessors(List<ISentryTransactionProcessor> value) { }

	[CompilerGenerated]
	internal void set_TransactionProcessorsProviders(List<Func`1<IEnumerable`1<ISentryTransactionProcessor>>> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Transport(ITransport value) { }

	[CompilerGenerated]
	public void set_UseAsyncFileIO(bool value) { }

	internal void SetupLogging() { }

	[NullableContext(2)]
	internal string TryGetDsnSpecificCacheDirectoryPath() { }

	[NullableContext(2)]
	internal string TryGetProcessSpecificCacheDirectoryPath() { }

}

