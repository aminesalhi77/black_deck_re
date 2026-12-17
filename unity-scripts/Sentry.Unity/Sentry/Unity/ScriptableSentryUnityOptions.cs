using System.Collections.Generic;
using Sentry.Unity.Integrations;
using UnityEngine;

namespace Sentry.Unity;

public class ScriptableSentryUnityOptions : ScriptableObject
{
	internal const string ConfigRootFolder = "Sentry";

	internal const string ConfigName = "SentryOptions";

	[field: SerializeField]
	public bool Enabled { get; set; }

	[field: SerializeField]
	public string? Dsn { get; set; }

	[field: SerializeField]
	public bool CaptureInEditor { get; set; }

	[field: SerializeField]
	public bool EnableLogDebouncing { get; set; }

	[field: SerializeField]
	public int DebounceTimeLog { get; set; }

	[field: SerializeField]
	public int DebounceTimeWarning { get; set; }

	[field: SerializeField]
	public int DebounceTimeError { get; set; }

	[field: SerializeField]
	public double TracesSampleRate { get; set; }

	[field: SerializeField]
	public bool AutoStartupTraces { get; set; }

	[field: SerializeField]
	public bool AutoSceneLoadTraces { get; set; }

	[field: SerializeField]
	public bool AutoAwakeTraces { get; set; }

	[field: SerializeField]
	public bool AutoSessionTracking { get; set; }

	[field: SerializeField]
	public int AutoSessionTrackingInterval { get; set; }

	[field: SerializeField]
	public string ReleaseOverride { get; set; }

	[field: SerializeField]
	public string EnvironmentOverride { get; set; }

	[field: SerializeField]
	public bool AttachStacktrace { get; set; }

	[field: SerializeField]
	public bool AttachScreenshot { get; set; }

	[field: SerializeField]
	public ScreenshotQuality ScreenshotQuality { get; set; }

	[field: SerializeField]
	public int ScreenshotCompression { get; set; }

	[field: SerializeField]
	public bool AttachViewHierarchy { get; set; }

	[field: SerializeField]
	public int MaxViewHierarchyRootObjects { get; set; }

	[field: SerializeField]
	public int MaxViewHierarchyObjectChildCount { get; set; }

	[field: SerializeField]
	public int MaxViewHierarchyDepth { get; set; }

	[field: SerializeField]
	public bool BreadcrumbsForLogs { get; set; }

	[field: SerializeField]
	public bool BreadcrumbsForWarnings { get; set; }

	[field: SerializeField]
	public bool BreadcrumbsForAsserts { get; set; }

	[field: SerializeField]
	public bool BreadcrumbsForErrors { get; set; }

	[field: SerializeField]
	public bool BreadcrumbsForExceptions { get; set; }

	[field: SerializeField]
	public bool CaptureLogErrorEvents { get; set; }

	[field: SerializeField]
	public int MaxBreadcrumbs { get; set; }

	[field: SerializeField]
	public ReportAssembliesMode ReportAssembliesMode { get; set; }

	[field: SerializeField]
	public bool SendDefaultPii { get; set; }

	[field: SerializeField]
	public bool IsEnvironmentUser { get; set; }

	[field: SerializeField]
	public bool EnableOfflineCaching { get; set; }

	[field: SerializeField]
	public int MaxCacheItems { get; set; }

	[field: SerializeField]
	public int InitCacheFlushTimeout { get; set; }

	[field: SerializeField]
	public float SampleRate { get; set; }

	[field: SerializeField]
	public int ShutdownTimeout { get; set; }

	[field: SerializeField]
	public int MaxQueueItems { get; set; }

	[field: SerializeField]
	public bool AnrDetectionEnabled { get; set; }

	[field: SerializeField]
	public int AnrTimeout { get; set; }

	[field: SerializeField]
	public bool CaptureFailedRequests { get; set; }

	[field: SerializeField]
	public List<int> FailedRequestStatusCodes { get; set; }

	[field: SerializeField]
	public bool FilterBadGatewayExceptions { get; set; }

	[field: SerializeField]
	public bool FilterWebExceptions { get; set; }

	[field: SerializeField]
	public bool FilterSocketExceptions { get; set; }

	[field: SerializeField]
	public bool IosNativeSupportEnabled { get; set; }

	[field: SerializeField]
	public bool AndroidNativeSupportEnabled { get; set; }

	[field: SerializeField]
	public bool NdkIntegrationEnabled { get; set; }

	[field: SerializeField]
	public bool NdkScopeSyncEnabled { get; set; }

	[field: SerializeField]
	public int PostGenerateGradleProjectCallbackOrder { get; set; }

	[field: SerializeField]
	public bool WindowsNativeSupportEnabled { get; set; }

	[field: SerializeField]
	public bool MacosNativeSupportEnabled { get; set; }

	[field: SerializeField]
	public bool LinuxNativeSupportEnabled { get; set; }

	[field: SerializeField]
	public bool Il2CppLineNumberSupportEnabled { get; set; }

	[field: SerializeField]
	public SentryRuntimeOptionsConfiguration? RuntimeOptionsConfiguration { get; set; }

	[field: SerializeField]
	public SentryBuildTimeOptionsConfiguration? BuildTimeOptionsConfiguration { get; set; }

	[field: SerializeField]
	public SentryOptionsConfiguration? OptionsConfiguration { get; set; }

	[field: SerializeField]
	public bool Debug { get; set; }

	[field: SerializeField]
	public bool DebugOnlyInEditor { get; set; }

	[field: SerializeField]
	public SentryLevel DiagnosticLevel { get; set; }

	public static string GetConfigPath(string? notDefaultConfigName = null)
	{
		return null;
	}

	public static SentryUnityOptions LoadSentryUnityOptions(ISentryUnityInfo unityInfo)
	{
		return null;
	}

	internal SentryUnityOptions? ToSentryUnityOptions(bool isBuilding, ISentryUnityInfo? unityInfo, IApplication? application = null)
	{
		return null;
	}

	internal void HandlePlatformRestrictedOptions(SentryUnityOptions options, ISentryUnityInfo? unityInfo, IApplication application)
	{
	}

	private void HandleExceptionFilter(SentryUnityOptions options)
	{
	}

	internal bool ShouldDebug(bool isEditorPlayer)
	{
		return false;
	}
}
