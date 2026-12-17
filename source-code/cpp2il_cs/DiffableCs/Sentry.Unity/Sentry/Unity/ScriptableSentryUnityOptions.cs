namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public class ScriptableSentryUnityOptions : ScriptableObject
{
	internal const string ConfigRootFolder = "Sentry"; //Field offset: 0x0
	internal const string ConfigName = "SentryOptions"; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private bool <Enabled>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	[SerializeField]
	private string <Dsn>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private bool <CaptureInEditor>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <EnableLogDebouncing>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	[SerializeField]
	private int <DebounceTimeLog>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private int <DebounceTimeWarning>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private int <DebounceTimeError>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[SerializeField]
	private double <TracesSampleRate>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoStartupTraces>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoSceneLoadTraces>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoAwakeTraces>k__BackingField; //Field offset: 0x42
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoSessionTracking>k__BackingField; //Field offset: 0x43
	[CompilerGenerated]
	[SerializeField]
	private int <AutoSessionTrackingInterval>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private string <ReleaseOverride>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private string <EnvironmentOverride>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private bool <AttachStacktrace>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private bool <AttachScreenshot>k__BackingField; //Field offset: 0x59
	[CompilerGenerated]
	[SerializeField]
	private ScreenshotQuality <ScreenshotQuality>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	private int <ScreenshotCompression>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <AttachViewHierarchy>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[SerializeField]
	private int <MaxViewHierarchyRootObjects>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private int <MaxViewHierarchyObjectChildCount>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	[SerializeField]
	private int <MaxViewHierarchyDepth>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private bool <BreadcrumbsForLogs>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[SerializeField]
	private bool <BreadcrumbsForWarnings>k__BackingField; //Field offset: 0x75
	[CompilerGenerated]
	[SerializeField]
	private bool <BreadcrumbsForAsserts>k__BackingField; //Field offset: 0x76
	[CompilerGenerated]
	[SerializeField]
	private bool <BreadcrumbsForErrors>k__BackingField; //Field offset: 0x77
	[CompilerGenerated]
	[SerializeField]
	private bool <BreadcrumbsForExceptions>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private bool <CaptureLogErrorEvents>k__BackingField; //Field offset: 0x79
	[CompilerGenerated]
	[SerializeField]
	private int <MaxBreadcrumbs>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	[SerializeField]
	private ReportAssembliesMode <ReportAssembliesMode>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private bool <SendDefaultPii>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	[SerializeField]
	private bool <IsEnvironmentUser>k__BackingField; //Field offset: 0x85
	[CompilerGenerated]
	[SerializeField]
	private bool <EnableOfflineCaching>k__BackingField; //Field offset: 0x86
	[CompilerGenerated]
	[SerializeField]
	private int <MaxCacheItems>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private int <InitCacheFlushTimeout>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	[SerializeField]
	private float <SampleRate>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private int <ShutdownTimeout>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	[SerializeField]
	private int <MaxQueueItems>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private bool <AnrDetectionEnabled>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	[SerializeField]
	private int <AnrTimeout>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private bool <CaptureFailedRequests>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <FailedRequestStatusCodes>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private bool <FilterBadGatewayExceptions>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private bool <FilterWebExceptions>k__BackingField; //Field offset: 0xB1
	[CompilerGenerated]
	[SerializeField]
	private bool <FilterSocketExceptions>k__BackingField; //Field offset: 0xB2
	[CompilerGenerated]
	[SerializeField]
	private bool <IosNativeSupportEnabled>k__BackingField; //Field offset: 0xB3
	[CompilerGenerated]
	[SerializeField]
	private bool <AndroidNativeSupportEnabled>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	[SerializeField]
	private bool <NdkIntegrationEnabled>k__BackingField; //Field offset: 0xB5
	[CompilerGenerated]
	[SerializeField]
	private bool <NdkScopeSyncEnabled>k__BackingField; //Field offset: 0xB6
	[CompilerGenerated]
	[SerializeField]
	private int <PostGenerateGradleProjectCallbackOrder>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private bool <WindowsNativeSupportEnabled>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	[SerializeField]
	private bool <MacosNativeSupportEnabled>k__BackingField; //Field offset: 0xBD
	[CompilerGenerated]
	[SerializeField]
	private bool <LinuxNativeSupportEnabled>k__BackingField; //Field offset: 0xBE
	[CompilerGenerated]
	[SerializeField]
	private bool <Il2CppLineNumberSupportEnabled>k__BackingField; //Field offset: 0xBF
	[CompilerGenerated]
	[Nullable(2)]
	[SerializeField]
	private SentryRuntimeOptionsConfiguration <RuntimeOptionsConfiguration>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[Nullable(2)]
	[SerializeField]
	private SentryBuildTimeOptionsConfiguration <BuildTimeOptionsConfiguration>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[Nullable(2)]
	[SerializeField]
	private SentryOptionsConfiguration <OptionsConfiguration>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private bool <Debug>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private bool <DebugOnlyInEditor>k__BackingField; //Field offset: 0xD9
	[CompilerGenerated]
	[SerializeField]
	private SentryLevel <DiagnosticLevel>k__BackingField; //Field offset: 0xDA

	public bool AndroidNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool AnrDetectionEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public int AnrTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool AttachScreenshot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool AttachStacktrace
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool AttachViewHierarchy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool AutoAwakeTraces
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool AutoSceneLoadTraces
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

	public int AutoSessionTrackingInterval
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool AutoStartupTraces
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool BreadcrumbsForAsserts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool BreadcrumbsForErrors
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool BreadcrumbsForExceptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool BreadcrumbsForLogs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool BreadcrumbsForWarnings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[Nullable(2)]
	public SentryBuildTimeOptionsConfiguration BuildTimeOptionsConfiguration
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public bool CaptureFailedRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool CaptureInEditor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool CaptureLogErrorEvents
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public int DebounceTimeError
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int DebounceTimeLog
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int DebounceTimeWarning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool Debug
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool DebugOnlyInEditor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public SentryLevel DiagnosticLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public string Dsn
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public bool Enabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool EnableLogDebouncing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool EnableOfflineCaching
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public string EnvironmentOverride
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public List<Int32> FailedRequestStatusCodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool FilterBadGatewayExceptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool FilterSocketExceptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool FilterWebExceptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool Il2CppLineNumberSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public int InitCacheFlushTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IosNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool IsEnvironmentUser
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool LinuxNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool MacosNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int MaxQueueItems
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int MaxViewHierarchyDepth
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int MaxViewHierarchyObjectChildCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int MaxViewHierarchyRootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool NdkIntegrationEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool NdkScopeSyncEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[Nullable(2)]
	public SentryOptionsConfiguration OptionsConfiguration
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public int PostGenerateGradleProjectCallbackOrder
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string ReleaseOverride
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ReportAssembliesMode ReportAssembliesMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public SentryRuntimeOptionsConfiguration RuntimeOptionsConfiguration
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public float SampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int ScreenshotCompression
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ScreenshotQuality ScreenshotQuality
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool SendDefaultPii
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public int ShutdownTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public double TracesSampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool WindowsNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public ScriptableSentryUnityOptions() { }

	[CompilerGenerated]
	public bool get_AndroidNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_AnrDetectionEnabled() { }

	[CompilerGenerated]
	public int get_AnrTimeout() { }

	[CompilerGenerated]
	public bool get_AttachScreenshot() { }

	[CompilerGenerated]
	public bool get_AttachStacktrace() { }

	[CompilerGenerated]
	public bool get_AttachViewHierarchy() { }

	[CompilerGenerated]
	public bool get_AutoAwakeTraces() { }

	[CompilerGenerated]
	public bool get_AutoSceneLoadTraces() { }

	[CompilerGenerated]
	public bool get_AutoSessionTracking() { }

	[CompilerGenerated]
	public int get_AutoSessionTrackingInterval() { }

	[CompilerGenerated]
	public bool get_AutoStartupTraces() { }

	[CompilerGenerated]
	public bool get_BreadcrumbsForAsserts() { }

	[CompilerGenerated]
	public bool get_BreadcrumbsForErrors() { }

	[CompilerGenerated]
	public bool get_BreadcrumbsForExceptions() { }

	[CompilerGenerated]
	public bool get_BreadcrumbsForLogs() { }

	[CompilerGenerated]
	public bool get_BreadcrumbsForWarnings() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public SentryBuildTimeOptionsConfiguration get_BuildTimeOptionsConfiguration() { }

	[CompilerGenerated]
	public bool get_CaptureFailedRequests() { }

	[CompilerGenerated]
	public bool get_CaptureInEditor() { }

	[CompilerGenerated]
	public bool get_CaptureLogErrorEvents() { }

	[CompilerGenerated]
	public int get_DebounceTimeError() { }

	[CompilerGenerated]
	public int get_DebounceTimeLog() { }

	[CompilerGenerated]
	public int get_DebounceTimeWarning() { }

	[CompilerGenerated]
	public bool get_Debug() { }

	[CompilerGenerated]
	public bool get_DebugOnlyInEditor() { }

	[CompilerGenerated]
	public SentryLevel get_DiagnosticLevel() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Dsn() { }

	[CompilerGenerated]
	public bool get_Enabled() { }

	[CompilerGenerated]
	public bool get_EnableLogDebouncing() { }

	[CompilerGenerated]
	public bool get_EnableOfflineCaching() { }

	[CompilerGenerated]
	public string get_EnvironmentOverride() { }

	[CompilerGenerated]
	public List<Int32> get_FailedRequestStatusCodes() { }

	[CompilerGenerated]
	public bool get_FilterBadGatewayExceptions() { }

	[CompilerGenerated]
	public bool get_FilterSocketExceptions() { }

	[CompilerGenerated]
	public bool get_FilterWebExceptions() { }

	[CompilerGenerated]
	public bool get_Il2CppLineNumberSupportEnabled() { }

	[CompilerGenerated]
	public int get_InitCacheFlushTimeout() { }

	[CompilerGenerated]
	public bool get_IosNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_IsEnvironmentUser() { }

	[CompilerGenerated]
	public bool get_LinuxNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_MacosNativeSupportEnabled() { }

	[CompilerGenerated]
	public int get_MaxBreadcrumbs() { }

	[CompilerGenerated]
	public int get_MaxCacheItems() { }

	[CompilerGenerated]
	public int get_MaxQueueItems() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyDepth() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyObjectChildCount() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyRootObjects() { }

	[CompilerGenerated]
	public bool get_NdkIntegrationEnabled() { }

	[CompilerGenerated]
	public bool get_NdkScopeSyncEnabled() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public SentryOptionsConfiguration get_OptionsConfiguration() { }

	[CompilerGenerated]
	public int get_PostGenerateGradleProjectCallbackOrder() { }

	[CompilerGenerated]
	public string get_ReleaseOverride() { }

	[CompilerGenerated]
	public ReportAssembliesMode get_ReportAssembliesMode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public SentryRuntimeOptionsConfiguration get_RuntimeOptionsConfiguration() { }

	[CompilerGenerated]
	public float get_SampleRate() { }

	[CompilerGenerated]
	public int get_ScreenshotCompression() { }

	[CompilerGenerated]
	public ScreenshotQuality get_ScreenshotQuality() { }

	[CompilerGenerated]
	public bool get_SendDefaultPii() { }

	[CompilerGenerated]
	public int get_ShutdownTimeout() { }

	[CompilerGenerated]
	public double get_TracesSampleRate() { }

	[CompilerGenerated]
	public bool get_WindowsNativeSupportEnabled() { }

	public static string GetConfigPath(string notDefaultConfigName = null) { }

	private void HandleExceptionFilter(SentryUnityOptions options) { }

	internal void HandlePlatformRestrictedOptions(SentryUnityOptions options, ISentryUnityInfo unityInfo, IApplication application) { }

	public static SentryUnityOptions LoadSentryUnityOptions(ISentryUnityInfo unityInfo) { }

	[CompilerGenerated]
	public void set_AndroidNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_AnrDetectionEnabled(bool value) { }

	[CompilerGenerated]
	public void set_AnrTimeout(int value) { }

	[CompilerGenerated]
	public void set_AttachScreenshot(bool value) { }

	[CompilerGenerated]
	public void set_AttachStacktrace(bool value) { }

	[CompilerGenerated]
	public void set_AttachViewHierarchy(bool value) { }

	[CompilerGenerated]
	public void set_AutoAwakeTraces(bool value) { }

	[CompilerGenerated]
	public void set_AutoSceneLoadTraces(bool value) { }

	[CompilerGenerated]
	public void set_AutoSessionTracking(bool value) { }

	[CompilerGenerated]
	public void set_AutoSessionTrackingInterval(int value) { }

	[CompilerGenerated]
	public void set_AutoStartupTraces(bool value) { }

	[CompilerGenerated]
	public void set_BreadcrumbsForAsserts(bool value) { }

	[CompilerGenerated]
	public void set_BreadcrumbsForErrors(bool value) { }

	[CompilerGenerated]
	public void set_BreadcrumbsForExceptions(bool value) { }

	[CompilerGenerated]
	public void set_BreadcrumbsForLogs(bool value) { }

	[CompilerGenerated]
	public void set_BreadcrumbsForWarnings(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_BuildTimeOptionsConfiguration(SentryBuildTimeOptionsConfiguration value) { }

	[CompilerGenerated]
	public void set_CaptureFailedRequests(bool value) { }

	[CompilerGenerated]
	public void set_CaptureInEditor(bool value) { }

	[CompilerGenerated]
	public void set_CaptureLogErrorEvents(bool value) { }

	[CompilerGenerated]
	public void set_DebounceTimeError(int value) { }

	[CompilerGenerated]
	public void set_DebounceTimeLog(int value) { }

	[CompilerGenerated]
	public void set_DebounceTimeWarning(int value) { }

	[CompilerGenerated]
	public void set_Debug(bool value) { }

	[CompilerGenerated]
	public void set_DebugOnlyInEditor(bool value) { }

	[CompilerGenerated]
	public void set_DiagnosticLevel(SentryLevel value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Dsn(string value) { }

	[CompilerGenerated]
	public void set_Enabled(bool value) { }

	[CompilerGenerated]
	public void set_EnableLogDebouncing(bool value) { }

	[CompilerGenerated]
	public void set_EnableOfflineCaching(bool value) { }

	[CompilerGenerated]
	public void set_EnvironmentOverride(string value) { }

	[CompilerGenerated]
	public void set_FailedRequestStatusCodes(List<Int32> value) { }

	[CompilerGenerated]
	public void set_FilterBadGatewayExceptions(bool value) { }

	[CompilerGenerated]
	public void set_FilterSocketExceptions(bool value) { }

	[CompilerGenerated]
	public void set_FilterWebExceptions(bool value) { }

	[CompilerGenerated]
	public void set_Il2CppLineNumberSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_InitCacheFlushTimeout(int value) { }

	[CompilerGenerated]
	public void set_IosNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_IsEnvironmentUser(bool value) { }

	[CompilerGenerated]
	public void set_LinuxNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_MacosNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_MaxBreadcrumbs(int value) { }

	[CompilerGenerated]
	public void set_MaxCacheItems(int value) { }

	[CompilerGenerated]
	public void set_MaxQueueItems(int value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyDepth(int value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyObjectChildCount(int value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyRootObjects(int value) { }

	[CompilerGenerated]
	public void set_NdkIntegrationEnabled(bool value) { }

	[CompilerGenerated]
	public void set_NdkScopeSyncEnabled(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_OptionsConfiguration(SentryOptionsConfiguration value) { }

	[CompilerGenerated]
	public void set_PostGenerateGradleProjectCallbackOrder(int value) { }

	[CompilerGenerated]
	public void set_ReleaseOverride(string value) { }

	[CompilerGenerated]
	public void set_ReportAssembliesMode(ReportAssembliesMode value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_RuntimeOptionsConfiguration(SentryRuntimeOptionsConfiguration value) { }

	[CompilerGenerated]
	public void set_SampleRate(float value) { }

	[CompilerGenerated]
	public void set_ScreenshotCompression(int value) { }

	[CompilerGenerated]
	public void set_ScreenshotQuality(ScreenshotQuality value) { }

	[CompilerGenerated]
	public void set_SendDefaultPii(bool value) { }

	[CompilerGenerated]
	public void set_ShutdownTimeout(int value) { }

	[CompilerGenerated]
	public void set_TracesSampleRate(double value) { }

	[CompilerGenerated]
	public void set_WindowsNativeSupportEnabled(bool value) { }

	internal bool ShouldDebug(bool isEditorPlayer) { }

	[NullableContext(2)]
	internal SentryUnityOptions ToSentryUnityOptions(bool isBuilding, ISentryUnityInfo unityInfo, IApplication application = null) { }

}

