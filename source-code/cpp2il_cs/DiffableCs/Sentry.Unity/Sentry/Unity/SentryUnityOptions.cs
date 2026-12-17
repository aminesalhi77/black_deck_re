namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(2)]
public sealed class SentryUnityOptions : SentryOptions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Char, Boolean> <>9__156_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__156_0(char c) { }

	}

	[Nullable(1)]
	public const string PackageName = "io.sentry.unity"; //Field offset: 0x0
	[CompilerGenerated]
	private bool <Enabled>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private bool <AutoStartupTraces>k__BackingField; //Field offset: 0x271
	[CompilerGenerated]
	private bool <AutoSceneLoadTraces>k__BackingField; //Field offset: 0x272
	[CompilerGenerated]
	private bool <CaptureInEditor>k__BackingField; //Field offset: 0x273
	[CompilerGenerated]
	private bool <EnableLogDebouncing>k__BackingField; //Field offset: 0x274
	[CompilerGenerated]
	private TimeSpan <DebounceTimeLog>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private TimeSpan <DebounceTimeWarning>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private TimeSpan <DebounceTimeError>k__BackingField; //Field offset: 0x288
	private CompressionLevelWithAuto _requestBodyCompressionLevel; //Field offset: 0x290
	[CompilerGenerated]
	private bool <AttachScreenshot>k__BackingField; //Field offset: 0x294
	[CompilerGenerated]
	private bool <AttachViewHierarchy>k__BackingField; //Field offset: 0x295
	[CompilerGenerated]
	private int <MaxViewHierarchyRootObjects>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private int <MaxViewHierarchyObjectChildCount>k__BackingField; //Field offset: 0x29C
	[CompilerGenerated]
	private int <MaxViewHierarchyDepth>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private ScreenshotQuality <ScreenshotQuality>k__BackingField; //Field offset: 0x2A4
	[CompilerGenerated]
	private int <ScreenshotCompression>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private bool <CaptureLogErrorEvents>k__BackingField; //Field offset: 0x2AC
	[CompilerGenerated]
	[Nullable(1)]
	private Dictionary<LogType, Boolean> <AddBreadcrumbsForLogType>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private TimeSpan <AnrTimeout>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private bool <FilterBadGatewayExceptions>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private bool <IosNativeSupportEnabled>k__BackingField; //Field offset: 0x2C1
	[CompilerGenerated]
	private NativeInitializationType <IosNativeInitializationType>k__BackingField; //Field offset: 0x2C4
	[CompilerGenerated]
	private bool <AndroidNativeSupportEnabled>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private NativeInitializationType <AndroidNativeInitializationType>k__BackingField; //Field offset: 0x2CC
	[CompilerGenerated]
	private bool <NdkIntegrationEnabled>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private bool <NdkScopeSyncEnabled>k__BackingField; //Field offset: 0x2D1
	[CompilerGenerated]
	private bool <WindowsNativeSupportEnabled>k__BackingField; //Field offset: 0x2D2
	[CompilerGenerated]
	private bool <MacosNativeSupportEnabled>k__BackingField; //Field offset: 0x2D3
	[CompilerGenerated]
	private bool <LinuxNativeSupportEnabled>k__BackingField; //Field offset: 0x2D4
	[CompilerGenerated]
	private bool <Il2CppLineNumberSupportEnabled>k__BackingField; //Field offset: 0x2D5
	[CompilerGenerated]
	private bool <PerformanceAutoInstrumentationEnabled>k__BackingField; //Field offset: 0x2D6
	[CompilerGenerated]
	private StackTraceMode <StackTraceMode>k__BackingField; //Field offset: 0x2D8
	private Func<Boolean> _beforeCaptureScreenshot; //Field offset: 0x2E0
	private Func<Boolean> _beforeCaptureViewHierarchy; //Field offset: 0x2E8
	internal string _defaultUserId; //Field offset: 0x2F0
	internal bool MultiThreading; //Field offset: 0x2F8
	[CompilerGenerated]
	private ContextWriter <NativeContextWriter>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private Action <NativeSupportCloseCallback>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	[Nullable(1)]
	private List<String> <SdkIntegrationNames>k__BackingField; //Field offset: 0x310

	[Nullable(1)]
	public Dictionary<LogType, Boolean> AddBreadcrumbsForLogType
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 16
	}

	public NativeInitializationType AndroidNativeInitializationType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool AndroidNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public TimeSpan AnrTimeout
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

	public bool AttachViewHierarchy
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

	public bool AutoStartupTraces
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	internal Func<Boolean> BeforeCaptureScreenshotInternal
	{
		internal get { } //Length: 8
	}

	internal Func<Boolean> BeforeCaptureViewHierarchyInternal
	{
		internal get { } //Length: 8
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

	public TimeSpan DebounceTimeError
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TimeSpan DebounceTimeLog
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TimeSpan DebounceTimeWarning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal string DefaultUserId
	{
		internal get { } //Length: 8
		internal set { } //Length: 200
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

	public bool FilterBadGatewayExceptions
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

	public NativeInitializationType IosNativeInitializationType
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

	internal ContextWriter NativeContextWriter
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 16
	}

	internal Action NativeSupportCloseCallback
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 16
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

	public bool PerformanceAutoInstrumentationEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public CompressionLevelWithAuto RequestBodyCompressionLevel
	{
		 get { } //Length: 8
		 set { } //Length: 24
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

	[Nullable(1)]
	internal List<String> SdkIntegrationNames
	{
		[CompilerGenerated]
		[NullableContext(1)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		internal set { } //Length: 16
	}

	public private StackTraceMode StackTraceMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool WindowsNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[NullableContext(1)]
	internal SentryUnityOptions(SentryMonoBehaviour behaviour, IApplication application, bool isBuilding) { }

	public SentryUnityOptions() { }

	[NullableContext(1)]
	internal SentryUnityOptions(bool isBuilding, IApplication application) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public Dictionary<LogType, Boolean> get_AddBreadcrumbsForLogType() { }

	[CompilerGenerated]
	public NativeInitializationType get_AndroidNativeInitializationType() { }

	[CompilerGenerated]
	public bool get_AndroidNativeSupportEnabled() { }

	[CompilerGenerated]
	public TimeSpan get_AnrTimeout() { }

	[CompilerGenerated]
	public bool get_AttachScreenshot() { }

	[CompilerGenerated]
	public bool get_AttachViewHierarchy() { }

	[CompilerGenerated]
	public bool get_AutoSceneLoadTraces() { }

	[CompilerGenerated]
	public bool get_AutoStartupTraces() { }

	internal Func<Boolean> get_BeforeCaptureScreenshotInternal() { }

	internal Func<Boolean> get_BeforeCaptureViewHierarchyInternal() { }

	[CompilerGenerated]
	public bool get_CaptureInEditor() { }

	[CompilerGenerated]
	public bool get_CaptureLogErrorEvents() { }

	[CompilerGenerated]
	public TimeSpan get_DebounceTimeError() { }

	[CompilerGenerated]
	public TimeSpan get_DebounceTimeLog() { }

	[CompilerGenerated]
	public TimeSpan get_DebounceTimeWarning() { }

	internal string get_DefaultUserId() { }

	[CompilerGenerated]
	public bool get_Enabled() { }

	[CompilerGenerated]
	public bool get_EnableLogDebouncing() { }

	[CompilerGenerated]
	public bool get_FilterBadGatewayExceptions() { }

	[CompilerGenerated]
	public bool get_Il2CppLineNumberSupportEnabled() { }

	[CompilerGenerated]
	public NativeInitializationType get_IosNativeInitializationType() { }

	[CompilerGenerated]
	public bool get_IosNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_LinuxNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_MacosNativeSupportEnabled() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyDepth() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyObjectChildCount() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyRootObjects() { }

	[CompilerGenerated]
	internal ContextWriter get_NativeContextWriter() { }

	[CompilerGenerated]
	internal Action get_NativeSupportCloseCallback() { }

	[CompilerGenerated]
	public bool get_NdkIntegrationEnabled() { }

	[CompilerGenerated]
	public bool get_NdkScopeSyncEnabled() { }

	[CompilerGenerated]
	public bool get_PerformanceAutoInstrumentationEnabled() { }

	public CompressionLevelWithAuto get_RequestBodyCompressionLevel() { }

	[CompilerGenerated]
	public int get_ScreenshotCompression() { }

	[CompilerGenerated]
	public ScreenshotQuality get_ScreenshotQuality() { }

	[CompilerGenerated]
	[NullableContext(1)]
	internal List<String> get_SdkIntegrationNames() { }

	[CompilerGenerated]
	public StackTraceMode get_StackTraceMode() { }

	[CompilerGenerated]
	public bool get_WindowsNativeSupportEnabled() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_AddBreadcrumbsForLogType(Dictionary<LogType, Boolean> value) { }

	[CompilerGenerated]
	public void set_AndroidNativeInitializationType(NativeInitializationType value) { }

	[CompilerGenerated]
	public void set_AndroidNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_AnrTimeout(TimeSpan value) { }

	[CompilerGenerated]
	public void set_AttachScreenshot(bool value) { }

	[CompilerGenerated]
	public void set_AttachViewHierarchy(bool value) { }

	[CompilerGenerated]
	public void set_AutoSceneLoadTraces(bool value) { }

	[CompilerGenerated]
	public void set_AutoStartupTraces(bool value) { }

	[CompilerGenerated]
	public void set_CaptureInEditor(bool value) { }

	[CompilerGenerated]
	public void set_CaptureLogErrorEvents(bool value) { }

	[CompilerGenerated]
	public void set_DebounceTimeError(TimeSpan value) { }

	[CompilerGenerated]
	public void set_DebounceTimeLog(TimeSpan value) { }

	[CompilerGenerated]
	public void set_DebounceTimeWarning(TimeSpan value) { }

	internal void set_DefaultUserId(string value) { }

	[CompilerGenerated]
	public void set_Enabled(bool value) { }

	[CompilerGenerated]
	public void set_EnableLogDebouncing(bool value) { }

	[CompilerGenerated]
	public void set_FilterBadGatewayExceptions(bool value) { }

	[CompilerGenerated]
	public void set_Il2CppLineNumberSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_IosNativeInitializationType(NativeInitializationType value) { }

	[CompilerGenerated]
	public void set_IosNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_LinuxNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_MacosNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyDepth(int value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyObjectChildCount(int value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyRootObjects(int value) { }

	[CompilerGenerated]
	internal void set_NativeContextWriter(ContextWriter value) { }

	[CompilerGenerated]
	internal void set_NativeSupportCloseCallback(Action value) { }

	[CompilerGenerated]
	public void set_NdkIntegrationEnabled(bool value) { }

	[CompilerGenerated]
	public void set_NdkScopeSyncEnabled(bool value) { }

	[CompilerGenerated]
	public void set_PerformanceAutoInstrumentationEnabled(bool value) { }

	public void set_RequestBodyCompressionLevel(CompressionLevelWithAuto value) { }

	[CompilerGenerated]
	public void set_ScreenshotCompression(int value) { }

	[CompilerGenerated]
	public void set_ScreenshotQuality(ScreenshotQuality value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	internal void set_SdkIntegrationNames(List<String> value) { }

	[CompilerGenerated]
	private void set_StackTraceMode(StackTraceMode value) { }

	[CompilerGenerated]
	public void set_WindowsNativeSupportEnabled(bool value) { }

	[NullableContext(1)]
	public void SetBeforeCaptureScreenshot(Func<Boolean> beforeAttachScreenshot) { }

	[NullableContext(1)]
	public void SetBeforeCaptureViewHierarchy(Func<Boolean> beforeAttachViewHierarchy) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

