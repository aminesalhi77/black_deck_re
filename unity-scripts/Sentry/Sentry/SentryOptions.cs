using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using Sentry.Http;
using Sentry.Integrations;
using Sentry.Internal;
using Sentry.Internal.ScopeStack;

namespace Sentry;

public class SentryOptions
{
	[Flags]
	internal enum DefaultIntegrations
	{
		AutoSessionTrackingIntegration = 1,
		AppDomainUnhandledExceptionIntegration = 2,
		AppDomainProcessExitIntegration = 4,
		UnobservedTaskExceptionIntegration = 8
	}

	[CompilerGenerated]
	private sealed class _003Cget_Integrations_003Ed__62 : IEnumerable<ISdkIntegration>, IEnumerable, IEnumerator<ISdkIntegration>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private ISdkIntegration _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public SentryOptions _003C_003E4__this;

		private List<ISdkIntegration>.Enumerator _003C_003E7__wrap1;

		ISdkIntegration IEnumerator<ISdkIntegration>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003Cget_Integrations_003Ed__62(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<ISdkIntegration> IEnumerable<ISdkIntegration>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private Dictionary<string, string>? _defaultTags;

	private readonly Lazy<string?> _lazyInstallationId;

	private bool? _isGlobalModeEnabled;

	private Lazy<IClientReportRecorder> _clientReportRecorder;

	private Lazy<ISentryStackTraceFactory> _sentryStackTraceFactory;

	private DefaultIntegrations _defaultIntegrations;

	private float? _sampleRate;

	private string? _dsn;

	internal Dsn? _parsedDsn;

	private readonly Lazy<string> _sentryBaseUrl;

	private Func<SentryEvent, SentryHint, SentryEvent?>? _beforeSend;

	private Func<SentryTransaction, SentryHint, SentryTransaction?>? _beforeSendTransaction;

	private Func<Breadcrumb, SentryHint, Breadcrumb?>? _beforeBreadcrumb;

	private int _maxQueueItems;

	private int _maxCacheItems;

	private TimeSpan FlushTimeout;

	private bool _debug;

	private IDiagnosticLogger? _diagnosticLogger;

	private Lazy<IList<StringOrRegex>> _failedRequestTargets;

	private IFileSystem? _fileSystem;

	private double? _tracesSampleRate;

	private double? _profilesSampleRate;

	private IList<StringOrRegex> _tracePropagationTargets;

	private StackTraceMode? _stackTraceMode;

	private readonly List<ISdkIntegration> _integrations;

	internal IScopeStackContainer? ScopeStackContainer { get; }

	internal string? InstallationId => null;

	public bool IsGlobalModeEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public IScopeObserver? ScopeObserver { get; set; }

	public bool EnableScopeSync { get; set; }

	public ITransport? Transport { get; set; }

	internal IClientReportRecorder ClientReportRecorder => null;

	internal ISentryStackTraceFactory SentryStackTraceFactory => null;

	internal int SentryVersion { get; }

	internal List<(Type Type, Lazy<ISentryEventExceptionProcessor> Lazy)> ExceptionProcessors { get; set; }

	internal List<ISentryTransactionProcessor>? TransactionProcessors { get; set; }

	internal List<(Type Type, Lazy<ISentryEventProcessor> Lazy)> EventProcessors { get; set; }

	internal List<Func<IEnumerable<ISentryEventProcessor>>> EventProcessorsProviders { get; set; }

	internal List<Func<IEnumerable<ISentryTransactionProcessor>>> TransactionProcessorsProviders { get; set; }

	internal List<Func<IEnumerable<ISentryEventExceptionProcessor>>> ExceptionProcessorsProviders { get; set; }

	internal IEnumerable<ISdkIntegration> Integrations
	{
		[IteratorStateMachine(typeof(_003Cget_Integrations_003Ed__62))]
		get
		{
			return null;
		}
	}

	internal List<IExceptionFilter>? ExceptionFilters { get; set; }

	public IList<StringOrRegex> TagFilters { get; }

	public IBackgroundWorker? BackgroundWorker { get; set; }

	internal ISentryHttpClientFactory? SentryHttpClientFactory { get; }

	public ISentryScopeStateProcessor SentryScopeStateProcessor { get; }

	internal List<StringOrRegex>? InAppExclude { get; set; }

	internal List<StringOrRegex>? InAppInclude { get; }

	public bool SendDefaultPii { get; set; }

	public bool IsEnvironmentUser { get; set; }

	public string? ServerName { get; }

	public bool AttachStacktrace { get; set; }

	public int MaxBreadcrumbs { get; set; }

	public float? SampleRate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string? Release { get; set; }

	public string? Distribution { get; }

	public string? Environment { get; set; }

	public string? Dsn
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Dsn ParsedDsn => null;

	internal Func<SentryEvent, SentryHint, SentryEvent?>? BeforeSendInternal => null;

	internal Func<SentryTransaction, SentryHint, SentryTransaction?>? BeforeSendTransactionInternal => null;

	internal Func<Breadcrumb, SentryHint, Breadcrumb?>? BeforeBreadcrumbInternal => null;

	public int MaxQueueItems
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int MaxCacheItems
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public TimeSpan ShutdownTimeout { get; set; }

	public DecompressionMethods DecompressionMethods { get; }

	public CompressionLevel RequestBodyCompressionLevel { get; set; }

	public bool RequestBodyCompressionBuffered { get; }

	public bool SendClientReports { get; }

	public IWebProxy? HttpProxy { get; }

	public Func<HttpMessageHandler>? CreateHttpMessageHandler { get; }

	public Action<HttpClient>? ConfigureClient { get; }

	public bool Debug
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public SentryLevel DiagnosticLevel { get; set; }

	public IDiagnosticLogger? DiagnosticLogger
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ReportAssembliesMode ReportAssembliesMode { get; set; }

	public DeduplicateMode DeduplicateMode { get; }

	public string? CacheDirectoryPath { get; set; }

	public bool CaptureFailedRequests { set; }

	public IList<HttpStatusCodeRange> FailedRequestStatusCodes { get; set; }

	internal IFileSystem FileSystem => null;

	public bool DisableFileWrite { get; set; }

	public TimeSpan InitCacheFlushTimeout { get; set; }

	public Dictionary<string, string> DefaultTags => null;

	internal bool IsPerformanceMonitoringEnabled => false;

	internal bool IsProfilingEnabled => false;

	public double? TracesSampleRate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public double? ProfilesSampleRate => null;

	public Func<TransactionSamplingContext, double?>? TracesSampler { get; }

	internal ITransactionProfilerFactory? TransactionProfilerFactory { get; }

	public StackTraceMode StackTraceMode
	{
		get
		{
			return StackTraceMode.Original;
		}
		set
		{
		}
	}

	public long MaxAttachmentSize { get; }

	public StartupTimeDetectionMode DetectStartupTime { get; set; }

	public TimeSpan AutoSessionTrackingInterval { get; set; }

	public bool AutoSessionTracking { get; set; }

	public bool UseAsyncFileIO { set; }

	public Func<bool>? CrashedLastRun { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public INetworkStatusListener? NetworkStatusListener { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	[CLSCompliant(false)]
	public Func<string, PEReader?>? AssemblyReader { get; }

	public string SpotlightUrl { get; }

	public bool EnableSpotlight { get; }

	internal SettingLocator SettingLocator { get; set; }

	internal bool InitNativeSdks { get; }

	internal List<Action<IHub>> PostInitCallbacks { get; }

	internal HttpClient GetHttpClient()
	{
		return null;
	}

	public void AddIntegration(ISdkIntegration integration)
	{
	}

	public void RemoveIntegration<TIntegration>() where TIntegration : ISdkIntegration
	{
	}

	public void AddExceptionFilter(IExceptionFilter exceptionFilter)
	{
	}

	public void RemoveExceptionFilter<TFilter>() where TFilter : IExceptionFilter
	{
	}

	public void AddInAppExclude(string prefix)
	{
	}

	public void AddExceptionProcessor(ISentryEventExceptionProcessor processor)
	{
	}

	public void AddEventProcessor(ISentryEventProcessor processor)
	{
	}

	public void AddTransactionProcessor(ISentryTransactionProcessor processor)
	{
	}

	public IEnumerable<ISentryEventProcessor> GetAllEventProcessors()
	{
		return null;
	}

	public IEnumerable<ISentryTransactionProcessor> GetAllTransactionProcessors()
	{
		return null;
	}

	public IEnumerable<ISentryEventExceptionProcessor> GetAllExceptionProcessors()
	{
		return null;
	}

	public void ApplyDefaultTags(IHasTags hasTags)
	{
	}

	internal void SetupLogging()
	{
	}

	internal string? TryGetDsnSpecificCacheDirectoryPath()
	{
		return null;
	}

	internal string? TryGetProcessSpecificCacheDirectoryPath()
	{
		return null;
	}
}
